using ASC.Model.BaseTypes;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using ASC.Web.Configuration;
using System.Security.Claims;
using ASC.Web.Models;
namespace ASC.Web.Data
{
    public class IdentitySeed : IIdentitySeed
    {
        public async Task Seed(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IOptions<ApplicationSettings> options)
        {
            var roles = options.Value.Roles.Split(new char[] { ',' });
            foreach (var role in roles)
            {
                // Thay .Result bằng await để tránh lỗi deadlock (treo ứng dụng)
                if (!await roleManager.RoleExistsAsync(role))
                {
                    IdentityRole storageRole = new IdentityRole { Name = role };
                    await roleManager.CreateAsync(storageRole);
                }
            }

            var admin = await userManager.FindByEmailAsync(options.Value.AdminEmail);
            if (admin == null)
            {
                // Đổi IdentityUser thành ApplicationUser
                ApplicationUser user = new ApplicationUser
                {
                    UserName = options.Value.AdminEmail,
                    Email = options.Value.AdminEmail,
                    FullName = options.Value.AdminName, // Gán tên cho Admin
                    EmailConfirmed = true
                };

                IdentityResult result = await userManager.CreateAsync(user, options.Value.AdminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, Roles.Admin.ToString());
                }
            }
        }
    }
}