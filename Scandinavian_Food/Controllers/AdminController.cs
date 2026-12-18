using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Scandinavian_Food.Models;
using Scandinavian_Food.Models.DataLayer;
using Scandinavian_Food.Models.DomainModels;
using Scandinavian_Food.Models.ViewModels;

namespace Scandinavian_Food.Controllers
{
    /// <summary>Admin user management.</summary>
    [Authorize(Roles = SeedData.AdminRole)]
    public class AdminController : Controller
    {
        private readonly UserManager<AppUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;

        public AdminController(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
        }

        public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext ctx)
        {
            ViewBag.Current = "Admin";
            ViewBag.AdminTab = "Users";
        }

        public async Task<IActionResult> Index()
        {
            List<AppUser> users = userManager.Users.OrderBy(u => u.NormalizedUserName).ToList();
            foreach (AppUser user in users)
            {
                user.RoleNames = await userManager.GetRolesAsync(user);
            }
            return View(new AdminVM { Users = users, Roles = roleManager.Roles.ToList() });
        }

        [HttpGet]
        public IActionResult Add() => View(new RegisterVM());

        [HttpPost]
        public async Task<IActionResult> Add(RegisterVM vm)
        {
            if (ModelState.IsValid)
            {
                var user = new AppUser { UserName = vm.Username };
                var result = await userManager.CreateAsync(user, vm.Password);
                if (result.Succeeded)
                {
                    TempData["message"] = $"Added {vm.Username}.";
                    return RedirectToAction(nameof(Index));
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            AppUser user = await userManager.FindByIdAsync(id);
            if (user == null)
            {
                return RedirectToAction(nameof(Index));
            }
            if (user.Id == userManager.GetUserId(User))
            {
                TempData["error"] = "You can't delete the account you're signed in with.";
                return RedirectToAction(nameof(Index));
            }

            IdentityResult result = await userManager.DeleteAsync(user);
            if (result.Succeeded)
            {
                TempData["message"] = $"Deleted {user.UserName}. Their posts now show as \"(deleted user)\".";
            }
            else
            {
                TempData["error"] = string.Join(" ", result.Errors.Select(e => e.Description));
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> AddToAdmin(string id)
        {
            if (!await roleManager.RoleExistsAsync(SeedData.AdminRole))
            {
                TempData["error"] = "The Admin role doesn't exist yet. Create it first.";
                return RedirectToAction(nameof(Index));
            }
            AppUser user = await userManager.FindByIdAsync(id);
            if (user != null)
            {
                await userManager.AddToRoleAsync(user, SeedData.AdminRole);
                TempData["message"] = $"{user.UserName} is now an admin.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> RemoveFromAdmin(string id)
        {
            AppUser user = await userManager.FindByIdAsync(id);
            if (user == null)
            {
                return RedirectToAction(nameof(Index));
            }
            if (user.Id == userManager.GetUserId(User))
            {
                TempData["error"] = "You can't remove your own admin role.";
                return RedirectToAction(nameof(Index));
            }
            await userManager.RemoveFromRoleAsync(user, SeedData.AdminRole);
            TempData["message"] = $"{user.UserName} is no longer an admin.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> CreateAdminRole()
        {
            if (!await roleManager.RoleExistsAsync(SeedData.AdminRole))
            {
                await roleManager.CreateAsync(new IdentityRole(SeedData.AdminRole));
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
