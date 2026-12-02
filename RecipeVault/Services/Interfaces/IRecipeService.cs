using RecipeVault.ViewModels.Home;
using RecipeVault.ViewModels.Recipe;

namespace RecipeVault.Services.Interfaces
{
    public interface IRecipeService
    {
        // Counts for the welcome page (recipes, cuisines, reviews, registered cooks).
        Task<WelcomeViewModel> GetWelcomeStatsAsync();

        Task<IEnumerable<RecipeAllViewModel>> GetAllAsync();

        Task<IEnumerable<RecipeAllViewModel>> GetLatestAsync(int count);

        Task<RecipeDetailsViewModel?> GetDetailsAsync(int id);

        Task<RecipeFormViewModel> GetEmptyFormAsync();

        Task<RecipeFormViewModel?> GetForEditAsync(int id);

        // Returns the AuthorId of the recipe, or null when the recipe does not exist.
        Task<string?> GetAuthorIdAsync(int id);

        Task<int> CreateAsync(RecipeFormViewModel model, string authorId);

        Task<bool> EditAsync(int id, RecipeFormViewModel model);

        Task<bool> DeleteAsync(int id);

        Task<ICollection<CuisineDropdownViewModel>> GetCuisinesAsync();

        Task<bool> AddReviewAsync(ReviewFormViewModel model, string userId, string authorName);
    }
}
