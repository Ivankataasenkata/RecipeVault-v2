using RecipeVault.ViewModels.Ingredient;

namespace RecipeVault.Services.Interfaces
{
    public interface IIngredientService
    {
        // Ingredients with recipe counts, optionally filtered by (part of) the name.
        Task<IngredientAllQueryModel> AllAsync(string? searchTerm);

        Task<bool> ExistsAsync(int id);

        // Case-insensitive name check used to avoid duplicates.
        Task<bool> ExistsByNameAsync(string name);

        Task<int> CreateAsync(IngredientFormViewModel model);

        Task<IngredientFormViewModel?> GetForEditAsync(int id);

        Task<bool> EditAsync(int id, IngredientFormViewModel model);

        // Deletes only an ingredient no recipe uses; returns false otherwise (or when missing).
        Task<bool> DeleteAsync(int id);
    }
}
