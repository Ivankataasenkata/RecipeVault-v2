using RecipeVault.ViewModels.Home;
using RecipeVault.ViewModels.Recipe;

namespace RecipeVault.Services.Interfaces
{
    public interface IRecipeService
    {
        // Data for the public welcome page: counts, cuisines, top-rated recipes, latest reviews.
        Task<WelcomeViewModel> GetWelcomeAsync(int topRatedCount, int reviewCount);

        // Recipe list, optionally narrowed by a free-text search over title, description and cuisine.
        Task<RecipeAllQueryModel> GetAllAsync(string? searchTerm);

        Task<IEnumerable<RecipeAllViewModel>> GetLatestAsync(int count);

        Task<IEnumerable<RecipeAllViewModel>> GetTopRatedAsync(int count);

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
