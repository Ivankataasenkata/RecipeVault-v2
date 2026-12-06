using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipeVault.Services.Interfaces;
using RecipeVault.ViewModels.Recipe;

using static RecipeVault.Common.ValidationConstants;

namespace RecipeVault.Controllers
{
    // Browsing is public; creating, editing and deleting require a signed-in user.
    // Only the recipe's author or an administrator may edit or delete it.
    public class RecipeController : Controller
    {
        private readonly IRecipeService recipeService;
        private readonly IFavoriteService favoriteService;

        public RecipeController(IRecipeService recipeService, IFavoriteService favoriteService)
        {
            this.recipeService = recipeService;
            this.favoriteService = favoriteService;
        }

        // GET: /Recipe?searchTerm=pasta&cuisineId=2&difficulty=Easy&sorting=HighestRated&currentPage=2
        [AllowAnonymous]
        public async Task<IActionResult> Index([FromQuery] RecipeAllQueryModel query)
        {
            var model = await recipeService.GetAllAsync(query);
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

            if (User.Identity?.IsAuthenticated == true)
            {
                model.IsFavorite = await favoriteService.IsFavoriteAsync(GetUserId(), id);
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
