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
    public class CustomersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;

        public CustomersController(
            UserManager<ApplicationUser> userManager,
            IEmailSender emailSender)
        {
            _userManager = userManager;
            _emailSender = emailSender;
        }

        public async Task<IActionResult> Index()
        {
            var customers = await _userManager.GetUsersInRoleAsync(Roles.User.ToString());
            var model = new CustomerListViewModel
            {
                Customers = customers.Select(u => new CustomerViewModel
                {
                    Id = u.Id,
                    UserName = u.FullName ?? u.UserName, // Hiển thị FullName
                    Email = u.Email,
                    IsActive = u.LockoutEnd == null || u.LockoutEnd < DateTime.UtcNow
                }).ToList()
            };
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

            var model = new CustomerViewModel
            {
                Id = user.Id,
                UserName = user.FullName ?? user.UserName, // Hiển thị FullName
                Email = user.Email,
                IsActive = user.LockoutEnd == null || user.LockoutEnd < DateTime.UtcNow
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CustomerViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByIdAsync(model.Id);
                if (user == null)
                {
                    return NotFound();
                }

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
                await _emailSender.SendEmailAsync(model.Email, "Account Status Updated", 
                    $"Your account status for ASC has been updated to: {(model.IsActive ? "Active" : "Deactive")}.");

                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
    }
}
