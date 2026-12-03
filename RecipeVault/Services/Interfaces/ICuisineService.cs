using RecipeVault.ViewModels.Cuisine;
using RecipeVault.ViewModels.Recipe;

namespace RecipeVault.Services.Interfaces
{
    public interface ICuisineService
    {
        // All cuisines with their recipe counts, alphabetically.
        Task<IEnumerable<CuisineAllViewModel>> AllAsync();

        // One cuisine with its recipes, or null when it does not exist.
        Task<CuisineDetailsViewModel?> DetailsAsync(int id);

        // Id/Name pairs for <select> lists.
        Task<ICollection<CuisineDropdownViewModel>> DropdownAsync();

        Task<bool> ExistsAsync(int id);

        Task<int> CreateAsync(CuisineFormViewModel model);

        Task<CuisineFormViewModel?> GetForEditAsync(int id);

        Task<bool> EditAsync(int id, CuisineFormViewModel model);

        // Deletes only a cuisine without recipes; returns false otherwise (or when missing).
        Task<bool> DeleteAsync(int id);
    }
}
