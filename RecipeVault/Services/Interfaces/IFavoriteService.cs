using RecipeVault.ViewModels.Favorite;

namespace RecipeVault.Services.Interfaces
{
    public interface IFavoriteService
    {
        // Adds the bookmark when missing, removes it when present.
        // Returns the new state (true = now a favourite), or null when the recipe does not exist.
        Task<bool?> ToggleAsync(string userId, int recipeId);

        Task<bool> IsFavoriteAsync(string userId, int recipeId);

        Task<int> CountForRecipeAsync(int recipeId);

        // The user's bookmarked recipes, most recently added first.
        Task<FavoriteListViewModel> MineAsync(string userId);
    }
}
