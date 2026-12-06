using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipeVault.Services.Interfaces;

namespace RecipeVault.Controllers
{
    // Bookmarks are personal, so every action requires a signed-in user.
    [Authorize]
    public class FavoriteController : Controller
    {
        private readonly IFavoriteService favoriteService;

        public FavoriteController(IFavoriteService favoriteService)
        {
            this.favoriteService = favoriteService;
        }

        // GET: /Favorite/Mine
        public async Task<IActionResult> Mine()
        {
            var model = await favoriteService.MineAsync(GetUserId());
            return View(model);
        }

        // POST: /Favorite/Toggle - add or remove the bookmark.
        // Called by favorites.js with fetch (answered with JSON, no reload) and, when
        // JavaScript is unavailable, by the plain form (answered with a redirect).
        // The anti-forgery token is required either way.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int recipeId, string? returnUrl)
        {
            bool? isFavorite = await favoriteService.ToggleAsync(GetUserId(), recipeId);
            if (isFavorite == null)
            {
                return NotFound();
            }

            if (IsAjaxRequest())
            {
                int count = await favoriteService.CountForRecipeAsync(recipeId);
                return Json(new { isFavorite = isFavorite.Value, count });
            }

            TempData["Info"] = isFavorite.Value
                ? "Saved to your favourites."
                : "Removed from your favourites.";

            // Only local URLs are followed, so the redirect cannot be pointed at another site.
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction("Details", "Recipe", new { id = recipeId });
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }

        private bool IsAjaxRequest()
        {
            return Request.Headers.XRequestedWith == "XMLHttpRequest";
        }
    }
}
