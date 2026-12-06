using RecipeVault.ViewModels.Home;
using RecipeVault.ViewModels.Recipe;

namespace RecipeVault.Services.Interfaces
{
    public interface IRecipeService
    {
        // Data for the public welcome page: counts, cuisines, top-rated recipes, latest reviews.
        Task<WelcomeViewModel> GetWelcomeAsync(int topRatedCount, int reviewCount);

        // One page of the recipe list: free-text search over title, description, cuisine and
        // ingredients, cuisine and difficulty filters, sort order and paging. Fills and returns the query model.
        Task<RecipeAllQueryModel> GetAllAsync(RecipeAllQueryModel query);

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
    }
}
