using ASC.Web.Areas.Accounts.Models;
using ASC.Web.Models;
using ASC.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASC.Model.BaseTypes;

namespace ASC.Web.Areas.Accounts.Controllers
{
    [Area("Accounts")]
    [Authorize(Roles = "Admin")]
    public class ServiceEngineersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IEmailSender _emailSender;

        public ServiceEngineersController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IEmailSender emailSender)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _emailSender = emailSender;
        }

        public async Task<IActionResult> Index()
        {
            var engineers = await _userManager.GetUsersInRoleAsync(Roles.Engineer.ToString());
            var model = new ServiceEngineerListViewModel
            {
                ServiceEngineers = engineers.Select(u => new ServiceEngineerViewModel
                {
                    Id = u.Id,
                    UserName = u.FullName ?? u.UserName, // Hiển thị FullName (nếu có)
                    Email = u.Email,
                    IsActive = u.LockoutEnd == null || u.LockoutEnd < DateTime.UtcNow
                }).ToList()
            };
            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new ServiceEngineerViewModel { IsEdit = false });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceEngineerViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email, // Sử dụng Email làm UserName để đảm bảo tính duy nhất và bảo mật
                    Email = model.Email,
                    FullName = model.UserName, // Lưu tên đầy đủ (Nguyễn Văn A) vào trường FullName mới
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(user, "P@ssw0rd"); // Default password
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, Roles.Engineer.ToString());
                    
                    // Send Email
                    await _emailSender.SendEmailAsync(model.Email, "Account Created", 
                        $"Your account for ASC has been created. Your username is {model.UserName} and your default password is P@ssw0rd. Please change it after your first login.");

                    return RedirectToAction(nameof(Index));
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var model = new ServiceEngineerViewModel
            {
                Id = user.Id,
                UserName = user.FullName ?? user.UserName, // Hiển thị FullName
                Email = user.Email,
                IsActive = user.LockoutEnd == null || user.LockoutEnd < DateTime.UtcNow,
                IsEdit = true
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ServiceEngineerViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByIdAsync(model.Id);
                if (user == null)
                {
                    return NotFound();
                }

                user.FullName = model.UserName; // Cập nhật FullName thay vì UserName
                user.Email = model.Email;
                user.UserName = model.Email; // Đảm bảo UserName luôn là Email để không bị lỗi ký tự

                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    // Handle Active/Deactive status
                    if (model.IsActive)
                    {
                        await _userManager.SetLockoutEndDateAsync(user, null);
                    }
                    else
                    {
                        await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
                    }

                    // Ép buộc đăng xuất nếu trạng thái thay đổi
                    await _userManager.UpdateSecurityStampAsync(user);

                    // Send Email
                    await _emailSender.SendEmailAsync(model.Email, "Account Updated", 
                        $"Your account for ASC has been updated. New details: Name - {model.UserName}, Status - {(model.IsActive ? "Active" : "Deactive")}.");

                    return RedirectToAction(nameof(Index));
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(model);
        }
    }
}
