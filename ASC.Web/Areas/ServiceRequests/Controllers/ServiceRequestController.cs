using ASC.Business.Interfaces;
using ASC.Model.BaseTypes;
using ASC.Model.Models;
using ASC.Web.Areas.ServiceRequests.Models;
using ASC.Web.Models;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR; 
using ASC.Web.Hubs;
namespace ASC.Web.Areas.ServiceRequests.Controllers;

[Area("ServiceRequests")]
[Authorize]
public class ServiceRequestController : Controller
{
    private readonly IServiceRequestOperations _serviceRequestOperations;
    private readonly IMasterDataCacheOperations _masterDataCacheOperations;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMapper _mapper;
    private readonly IHubContext<ServiceRequestHub> _hubContext; // KHAI BÁO HUB

    public ServiceRequestController(
        IServiceRequestOperations serviceRequestOperations,
        IMasterDataCacheOperations masterDataCacheOperations,
        UserManager<ApplicationUser> userManager,
        IMapper mapper,
        IHubContext<ServiceRequestHub> hubContext) // TIÊM HUB VÀO CONSTRUCTOR
    {
        _serviceRequestOperations = serviceRequestOperations;
        _masterDataCacheOperations = masterDataCacheOperations;
        _userManager = userManager;
        _mapper = mapper;
        _hubContext = hubContext;
    }

    [HttpGet]
    [Authorize(Roles = "User")]
    public async Task<IActionResult> NewServiceRequest()
    {
        var model = await BuildRequestModelAsync();
        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = "User")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> NewServiceRequest(NewServiceRequestViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var fallback = await BuildRequestModelAsync(model);
            return View(fallback);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user?.Email == null)
        {
            return RedirectToAction("Login", "Account", new { area = string.Empty });
        }

        var entity = _mapper.Map<ServiceRequest>(model);
        entity.PartitionKey = user.Email;
        entity.RowKey = Guid.NewGuid().ToString();
        entity.Status = Status.New.ToString();
        entity.ServiceEngineer = string.IsNullOrWhiteSpace(model.ServiceEngineer) ? "Unassigned" : model.ServiceEngineer!;
        entity.RequestedDate = DateTime.UtcNow;
        entity.CreatedBy = user.Email;
        entity.UpdatedBy = user.Email;
        entity.CreatedDate = DateTime.UtcNow;
        entity.UpdatedDate = DateTime.UtcNow;

        var created = await _serviceRequestOperations.CreateAsync(entity);
        if (!created)
        {
            ModelState.AddModelError(string.Empty, "Could not create a new service request.");
            var fallback = await BuildRequestModelAsync(model);
            return View(fallback);
        }

        TempData["Message"] = "Service request created successfully.";
        return RedirectToAction(nameof(Dashboard));
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Engineer,User")]
    public async Task<IActionResult> Dashboard()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user?.Email == null)
        {
            return RedirectToAction("Login", "Account", new { area = string.Empty });
        }

        var roles = await _userManager.GetRolesAsync(user);
        var requests = await _serviceRequestOperations.GetDashboardRequestsAsync(user.Email, roles);
        return View(new DashboardViewModel { Requests = requests });
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Engineer,User")]
    public async Task<IActionResult> ServiceRequestDetails(string id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user?.Email == null)
        {
            return RedirectToAction("Login", "Account", new { area = string.Empty });
        }

        var roles = await _userManager.GetRolesAsync(user);
        var requests = await _serviceRequestOperations.GetDashboardRequestsAsync(user.Email, roles);

        var request = requests.FirstOrDefault(x => x.RowKey == id);

        if (request == null)
        {
            return NotFound();
        }

        return View(request);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Engineer,Admin")]
    // THÊM THAM SỐ: serviceEngineerNotes để hứng dữ liệu từ textarea trong View
    public async Task<IActionResult> UpdateServiceRequestStatus(string id, string status, string serviceEngineerNotes)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user?.Email == null) return RedirectToAction("Login", "Account", new { area = string.Empty });

        var roles = await _userManager.GetRolesAsync(user);
        var requests = await _serviceRequestOperations.GetDashboardRequestsAsync(user.Email, roles);
        var request = requests.FirstOrDefault(x => x.RowKey == id);

        if (request == null) return NotFound();

        // --- CẬP NHẬT DỮ LIỆU ---
        request.Status = status;
        request.UpdatedBy = user.Email;
        request.UpdatedDate = DateTime.UtcNow;

        // LƯU GHI CHÚ MỚI VÀO ENTITY (Đây là bước bạn bị thiếu)
        request.ServiceEngineerNotes = serviceEngineerNotes;

        if (status == Status.Completed.ToString())
        {
            request.CompletedDate = DateTime.UtcNow;
        }

        // LƯU XUỐNG DATABASE
        var result = await _serviceRequestOperations.UpdateAsync(request);

        if (result)
        {
            // Gửi ghi chú vừa mới cập nhật để các máy khác thấy luôn
            string notesToSend = !string.IsNullOrWhiteSpace(serviceEngineerNotes)
                                 ? serviceEngineerNotes
                                 : "Không có ghi chú.";

            // PHÁT TÍN HIỆU REAL-TIME
            await _hubContext.Clients.All.SendAsync("ReceiveStatusUpdate", id, status, notesToSend);

            TempData["Message"] = $"Service request updated to {status} successfully.";
        }
        else
        {
            TempData["Message"] = "Failed to update service request.";
        }

        return RedirectToAction(nameof(ServiceRequestDetails), new { id = id });
    }

    private async Task<NewServiceRequestViewModel> BuildRequestModelAsync(NewServiceRequestViewModel? source = null)
    {
        var cache = await _masterDataCacheOperations.GetMasterDataCacheAsync();
        var engineers = await _userManager.GetUsersInRoleAsync(Roles.Engineer.ToString());

        var model = source ?? new NewServiceRequestViewModel();
        model.VehicleNameOptions = cache.VehicleNames.Select(v => v.Name).OrderBy(x => x).ToList();
        model.VehicleTypeOptions = cache.VehicleTypes.Select(v => v.Name).OrderBy(x => x).ToList();
        model.EngineerOptions = engineers
            .Where(x => !string.IsNullOrWhiteSpace(x.Email))
            .Select(x => x.Email!)
            .OrderBy(x => x)
            .ToList();

        return model;
    }
}
