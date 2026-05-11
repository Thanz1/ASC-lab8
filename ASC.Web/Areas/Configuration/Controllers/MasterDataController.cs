using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ASC.Business.Interfaces;
using ASC.Model.Models;
using ASC.Web.Areas.Configuration.Models;
using AutoMapper;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ASC.Web.Areas.Configuration.Controllers;

[Area("Configuration")]
[Authorize(Roles = "Admin")]
public class MasterDataController : Controller
{
    private readonly IMasterDataOperations _masterDataOperations;
    private readonly IMasterDataCacheOperations _masterDataCacheOperations;
    private readonly IMapper _mapper;

    public MasterDataController(
        IMasterDataOperations masterDataOperations,
        IMasterDataCacheOperations masterDataCacheOperations,
        IMapper mapper)
    {
        _masterDataOperations = masterDataOperations;
        _masterDataCacheOperations = masterDataCacheOperations;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> MasterKeys()
    {
        var masterKeys = await _masterDataOperations.GetAllMasterKeysAsync();
        var model = new MasterKeysViewModel
        {
            Keys = _mapper.Map<List<MasterDataKeyViewModel>>(masterKeys),
            NewKey = new MasterDataKeyViewModel()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MasterKeys(MasterKeysViewModel model)
    {
        ClearIrrelevantModelStateForKeys();

        if (model.NewKey != null && !string.IsNullOrWhiteSpace(model.NewKey.Name))
        {
            var masterKey = new MasterDataKey(model.NewKey.Name)
            {
                Name = model.NewKey.Name,
                IsActive = true,
                CreatedBy = User.Identity?.Name ?? string.Empty,
                UpdatedBy = User.Identity?.Name ?? string.Empty,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow
            };

            var result = await _masterDataOperations.InsertMasterKeyAsync(masterKey);
            if (result)
            {
                await _masterDataCacheOperations.RefreshMasterDataCacheAsync();
                return RedirectToAction(nameof(MasterKeys));
            }
        }

        var keys = await _masterDataOperations.GetAllMasterKeysAsync();
        model.Keys = _mapper.Map<List<MasterDataKeyViewModel>>(keys);
        model.NewKey ??= new MasterDataKeyViewModel();
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> MasterValues(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return RedirectToAction(nameof(MasterKeys));

        var masterValues = await _masterDataOperations.GetAllMasterValuesByKeyAsync(key);
        var parent = await _masterDataOperations.GetMasterKeyByNameAsync(key);
        var model = new MasterValuesViewModel
        {
            Values = _mapper.Map<List<MasterDataValueViewModel>>(masterValues),
            NewValue = new MasterDataValueViewModel { PartitionKey = key },
            ParentKey = parent != null ? _mapper.Map<MasterDataKeyViewModel>(parent) : null
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MasterValues(MasterValuesViewModel model)
    {
        ClearIrrelevantModelStateForValues();

        if (model.NewValue != null && !string.IsNullOrWhiteSpace(model.NewValue.Name)
                                   && !string.IsNullOrWhiteSpace(model.NewValue.PartitionKey))
        {
            var masterValue = new MasterDataValue(model.NewValue.PartitionKey, model.NewValue.Name)
            {
                Name = model.NewValue.Name,
                IsActive = true,
                CreatedBy = User.Identity?.Name ?? string.Empty,
                UpdatedBy = User.Identity?.Name ?? string.Empty,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow
            };

            var result = await _masterDataOperations.InsertMasterValueAsync(masterValue);
            if (result)
            {
                await _masterDataCacheOperations.RefreshMasterDataCacheAsync();
                return RedirectToAction(nameof(MasterValues), new { key = model.NewValue.PartitionKey });
            }
        }

        var partitionKey = model.NewValue?.PartitionKey;
        if (string.IsNullOrEmpty(partitionKey) && model.ParentKey != null)
            partitionKey = model.ParentKey.PartitionKey;

        if (string.IsNullOrEmpty(partitionKey))
        {
            return RedirectToAction(nameof(MasterKeys));
        }

        var values = await _masterDataOperations.GetAllMasterValuesByKeyAsync(partitionKey);
        var parent = await _masterDataOperations.GetMasterKeyByNameAsync(partitionKey);
        model.Values = _mapper.Map<List<MasterDataValueViewModel>>(values);
        model.ParentKey = parent != null ? _mapper.Map<MasterDataKeyViewModel>(parent) : null;
        model.NewValue ??= new MasterDataValueViewModel { PartitionKey = partitionKey };
        return View(model);
    }

    /// <summary>Import value names from column A of the first worksheet (.xlsx). Row 1 = header (skipped).</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadValuesExcel(string key, IFormFile excelFile)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            TempData["Error"] = "Missing master data key.";
            return RedirectToAction(nameof(MasterKeys));
        }

        if (excelFile == null || excelFile.Length == 0)
        {
            TempData["Error"] = "Please choose an Excel file (.xlsx).";
            return RedirectToAction(nameof(MasterValues), new { key });
        }

        if (!excelFile.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
        {
            TempData["Error"] = "Only .xlsx files are supported.";
            return RedirectToAction(nameof(MasterValues), new { key });
        }

        var existing = await _masterDataOperations.GetAllMasterValuesByKeyAsync(key);
        var existingNames = new HashSet<string>(
            existing.Select(v => v.Name),
            StringComparer.OrdinalIgnoreCase);

        try
        {
            using var stream = excelFile.OpenReadStream();
            using var workbook = new XLWorkbook(stream);
            var worksheet = workbook.Worksheet(1);
            var userName = User.Identity?.Name ?? string.Empty;

            foreach (var row in worksheet.RowsUsed().Skip(1))
            {
                var name = row.Cell(1).GetString().Trim();
                if (string.IsNullOrWhiteSpace(name) || existingNames.Contains(name))
                    continue;

                var entity = new MasterDataValue(key, name)
                {
                    Name = name,
                    IsActive = true,
                    CreatedBy = userName,
                    UpdatedBy = userName,
                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow
                };
                await _masterDataOperations.InsertMasterValueAsync(entity);
                existingNames.Add(name);
            }

            await _masterDataCacheOperations.RefreshMasterDataCacheAsync();
            TempData["Message"] = "Excel import completed.";
        }
        catch (Exception)
        {
            TempData["Error"] = "Could not read the Excel file. Ensure it is a valid .xlsx.";
        }

        return RedirectToAction(nameof(MasterValues), new { key });
    }

    [HttpGet]
    public async Task<IActionResult> EditKey(string key)
    {
        var masterKey = await _masterDataOperations.GetMasterKeyByNameAsync(key);
        if (masterKey == null) return NotFound();

        return View(_mapper.Map<MasterDataKeyViewModel>(masterKey));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditKey(MasterDataKeyViewModel model)
    {
        if (model.PartitionKey != null)
        {
            var entity = _mapper.Map<MasterDataKey>(model);
            var result = await _masterDataOperations.UpdateMasterKeyAsync(model.PartitionKey, entity);
            if (result)
            {
                await _masterDataCacheOperations.RefreshMasterDataCacheAsync();
                return RedirectToAction(nameof(MasterKeys));
            }
        }
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> EditValue(string key, string value)
    {
        var masterValue = await _masterDataOperations.GetMasterValueByNameAsync(key, value);
        if (masterValue == null) return NotFound();

        var vm = new MasterValuesViewModel
        {
            NewValue = _mapper.Map<MasterDataValueViewModel>(masterValue),
            ParentKey = _mapper.Map<MasterDataKeyViewModel>(await _masterDataOperations.GetMasterKeyByNameAsync(key))
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditValue(MasterValuesViewModel model)
    {
        foreach (var k in ModelState.Keys.Where(x => x.StartsWith("Values", StringComparison.Ordinal) || x.StartsWith("ParentKey", StringComparison.Ordinal)).ToList())
            ModelState.Remove(k);

        if (model.NewValue?.PartitionKey != null && model.NewValue.RowKey != null)
        {
            var entity = _mapper.Map<MasterDataValue>(model.NewValue);
            var result = await _masterDataOperations.UpdateMasterValueAsync(
                model.NewValue.PartitionKey,
                model.NewValue.RowKey,
                entity);
            if (result)
            {
                await _masterDataCacheOperations.RefreshMasterDataCacheAsync();
                return RedirectToAction(nameof(MasterValues), new { key = model.NewValue.PartitionKey });
            }
        }

        model.ParentKey = model.NewValue?.PartitionKey != null
            ? _mapper.Map<MasterDataKeyViewModel>(await _masterDataOperations.GetMasterKeyByNameAsync(model.NewValue.PartitionKey))
            : null;
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleKeyStatus(string key)
    {
        var masterKey = await _masterDataOperations.GetMasterKeyByNameAsync(key);
        if (masterKey != null)
        {
            masterKey.IsActive = !masterKey.IsActive;
            await _masterDataOperations.UpdateMasterKeyAsync(key, masterKey);
            await _masterDataCacheOperations.RefreshMasterDataCacheAsync();
        }
        return RedirectToAction(nameof(MasterKeys));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleValueStatus(string key, string value)
    {
        var masterValue = await _masterDataOperations.GetMasterValueByNameAsync(key, value);
        if (masterValue != null)
        {
            masterValue.IsActive = !masterValue.IsActive;
            await _masterDataOperations.UpdateMasterValueAsync(key, value, masterValue);
            await _masterDataCacheOperations.RefreshMasterDataCacheAsync();
        }
        return RedirectToAction(nameof(MasterValues), new { key });
    }

    private void ClearIrrelevantModelStateForKeys()
    {
        foreach (var k in ModelState.Keys.Where(x =>
                     x.StartsWith("Keys[", StringComparison.Ordinal) ||
                     x.Equals("Keys", StringComparison.Ordinal)).ToList())
            ModelState.Remove(k);
    }

    private void ClearIrrelevantModelStateForValues()
    {
        foreach (var k in ModelState.Keys.Where(x =>
                     x.StartsWith("Values[", StringComparison.Ordinal) ||
                     x.Equals("Values", StringComparison.Ordinal) ||
                     x.StartsWith("ParentKey", StringComparison.Ordinal)).ToList())
            ModelState.Remove(k);
    }
}
