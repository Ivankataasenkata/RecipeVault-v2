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
    // Reviews have no pages of their own: both actions are POSTs from the recipe details page
    // and redirect back to it. Only signed-in users may review; only the review's author
    // or an administrator may delete it.
    [Authorize]
    public class ReviewController : Controller
    {
        private readonly IReviewService reviewService;
        private readonly UserManager<ApplicationUser> userManager;

        public ReviewController(IReviewService reviewService, UserManager<ApplicationUser> userManager)
        {
            this.reviewService = reviewService;
            this.userManager = userManager;
        }

        // POST: /Review/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(ReviewFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ReviewError"] = "Please pick a rating from 1 to 5 and keep the comment under 1000 characters.";
                return RedirectToDetails(model.RecipeId);
            }

            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            bool success = await reviewService.AddAsync(model, user.Id, user.DisplayName);
            if (!success)
            {
                return NotFound();
            }

            TempData["Success"] = "Thanks for your review!";
            return RedirectToDetails(model.RecipeId);
        }

        // POST: /Review/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await reviewService.GetOwnershipAsync(id);
            if (review == null)
            {
                return NotFound();
            }

            string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            bool isOwner = review.UserId != null && review.UserId == currentUserId;
            if (!isOwner && !User.IsInRole(AdministratorRoleName))
            {
                return Forbid();
            }

            await reviewService.DeleteAsync(id);
            TempData["Info"] = "The review was removed.";
            return RedirectToDetails(review.RecipeId);
        }

        private IActionResult RedirectToDetails(int recipeId)
        {
            return RedirectToAction("Details", "Recipe", new { id = recipeId });
        }
    }
}
