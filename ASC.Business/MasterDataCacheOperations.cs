using ASC.Business.Interfaces;
using ASC.DataAccess.Interfaces;
using ASC.Model.BaseTypes;
using ASC.Model.Models;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace ASC.Business;

public class MasterDataCacheOperations : IMasterDataCacheOperations
{
    private const string CacheKey = "MasterDataCache";
    private readonly IDistributedCache _cache;
    private readonly IUnitOfWork _unitOfWork;

    public MasterDataCacheOperations(IDistributedCache cache, IUnitOfWork unitOfWork)
    {
        _cache = cache;
        _unitOfWork = unitOfWork;
    }

    public async Task<MasterDataCache> GetMasterDataCacheAsync()
    {
        var fromCache = await _cache.GetStringAsync(CacheKey);
        if (!string.IsNullOrWhiteSpace(fromCache))
        {
            var cached = JsonSerializer.Deserialize<MasterDataCache>(fromCache);
            if (cached != null)
            {
                return cached;
            }
        }

        var fromDb = await BuildMasterDataCacheAsync();
        await SaveToCacheAsync(fromDb);
        return fromDb;
    }

    public async Task RefreshMasterDataCacheAsync()
    {
        var latest = await BuildMasterDataCacheAsync();
        await SaveToCacheAsync(latest);
    }

    private async Task<MasterDataCache> BuildMasterDataCacheAsync()
    {
        var allValues = await _unitOfWork.Repository<MasterDataValue>().FindAllAsync();
        return new MasterDataCache
        {
            VehicleNames = allValues
                .Where(v => v.PartitionKey == MasterKeys.VehicleName.ToString() && v.IsActive)
                .ToList(),
            VehicleTypes = allValues
                .Where(v => v.PartitionKey == MasterKeys.VehicleType.ToString() && v.IsActive)
                .ToList()
        };
    }

    private Task SaveToCacheAsync(MasterDataCache cacheData)
    {
        var json = JsonSerializer.Serialize(cacheData);
        return _cache.SetStringAsync(CacheKey, json, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(4)
        });
    }
}
