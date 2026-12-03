using RecipeVault.ViewModels.Recipe;

namespace RecipeVault.Services.Interfaces
{
    public interface IReviewService
    {
        // Reviews of one recipe, newest first.
        Task<IEnumerable<ReviewViewModel>> ByRecipeAsync(int recipeId);

        // Adds a review; returns false when the recipe does not exist.
        Task<bool> AddAsync(ReviewFormViewModel model, string userId, string authorName);

        // Who wrote the review and on which recipe (null when the review is missing).
        Task<ReviewOwnershipViewModel?> GetOwnershipAsync(int reviewId);

        Task<bool> DeleteAsync(int reviewId);
    }
}
