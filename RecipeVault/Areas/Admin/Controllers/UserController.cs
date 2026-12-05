using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using RecipeVault.Services.Interfaces;

namespace RecipeVault.Areas.Admin.Controllers
{
    // Lists registered users and lets an administrator grant or revoke the Administrator role.
    public class UserController : BaseAdminController
    {
        private readonly IUserService userService;

        public UserController(IUserService userService)
        {
            this.userService = userService;
        }

        // GET: /Admin/User
        public async Task<IActionResult> Index()
        {
            var model = await userService.AllAsync();
            return View(model);
        }

        // POST: /Admin/User/MakeAdmin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MakeAdmin(string id)
        {
            bool success = await userService.MakeAdministratorAsync(id);
            if (!success)
            {
                return NotFound();
            }

            TempData["Success"] = "The user is now an administrator.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Admin/User/RemoveAdmin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveAdmin(string id)
        {
            // An administrator cannot demote themselves, so the site is never left without one.
            if (id == User.FindFirstValue(ClaimTypes.NameIdentifier))
            {
                TempData["Error"] = "You cannot remove your own administrator role.";
                return RedirectToAction(nameof(Index));
            }

            bool success = await userService.RemoveAdministratorAsync(id);
            if (!success)
            {
                return NotFound();
            }

            TempData["Info"] = "The administrator role was removed.";
            return RedirectToAction(nameof(Index));
        }
    }
}
