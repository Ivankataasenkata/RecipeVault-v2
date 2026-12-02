using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RecipeVault.Models;
using RecipeVault.Services.Interfaces;
using RecipeVault.ViewModels.Recipe;

using static RecipeVault.Common.ValidationConstants;

namespace RecipeVault.Controllers
{
    // Browsing is public; creating, editing, deleting and reviewing require a signed-in user.
    // Only the recipe's author or an administrator may edit or delete it.
    public class RecipeController : Controller
    {
        private readonly IRecipeService recipeService;
        private readonly UserManager<ApplicationUser> userManager;

        public RecipeController(IRecipeService recipeService, UserManager<ApplicationUser> userManager)
        {
            this.recipeService = recipeService;
            this.userManager = userManager;
        }

        // GET: /Recipe?searchTerm=pasta
        [AllowAnonymous]
        public async Task<IActionResult> Index(string? searchTerm)
        {
            var model = await recipeService.GetAllAsync(searchTerm);
            return View(model);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var model = await recipeService.GetDetailsAsync(id);
            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Create()
        {
            var model = await recipeService.GetEmptyFormAsync();
            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RecipeFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Cuisines = await recipeService.GetCuisinesAsync();
                return View(model);
            }

            int newId = await recipeService.CreateAsync(model, GetUserId());
            return RedirectToAction(nameof(Details), new { id = newId });
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var accessResult = await CheckOwnershipAsync(id);
            if (accessResult != null)
            {
                return accessResult;
            }

            var model = await recipeService.GetForEditAsync(id);
            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RecipeFormViewModel model)
        {
            var accessResult = await CheckOwnershipAsync(id);
            if (accessResult != null)
            {
                return accessResult;
            }

            if (!ModelState.IsValid)
            {
                model.Cuisines = await recipeService.GetCuisinesAsync();
                return View(model);
            }

            bool success = await recipeService.EditAsync(id, model);
            if (!success)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var accessResult = await CheckOwnershipAsync(id);
            if (accessResult != null)
            {
                return accessResult;
            }

            var model = await recipeService.GetDetailsAsync(id);
            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var accessResult = await CheckOwnershipAsync(id);
            if (accessResult != null)
            {
                return accessResult;
            }

            await recipeService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // POST: /Recipe/AddReview - leave a review on a recipe's details page
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(ReviewFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // The form lives on the Details page; pass the error back via TempData.
                TempData["ReviewError"] = "Please pick a rating from 1 to 5 and keep the comment under 1000 characters.";
                return RedirectToAction(nameof(Details), new { id = model.RecipeId });
            }

            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            bool success = await recipeService.AddReviewAsync(model, user.Id, user.DisplayName);
            if (!success)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Details), new { id = model.RecipeId });
        }

        // ----- helpers -----

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }

        private bool IsAdministrator()
        {
            return User.IsInRole(AdministratorRoleName);
        }

        // Returns null when the current user may modify the recipe,
        // NotFound when the recipe is missing, Forbid otherwise.
        private async Task<IActionResult?> CheckOwnershipAsync(int recipeId)
        {
            string? authorId = await recipeService.GetAuthorIdAsync(recipeId);
            if (authorId == null)
            {
                return NotFound();
            }

            if (authorId != GetUserId() && !IsAdministrator())
            {
                return Forbid();
            }

            return null;
        }
    }
}
