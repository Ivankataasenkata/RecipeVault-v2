using RecipeVault.ViewModels.Recipe;

namespace RecipeVault.ViewModels.Favorite
{
    // "My Favorites" page: the signed-in user's bookmarked recipes, newest bookmark first.
    public class FavoriteListViewModel
    {
        public int TotalCount { get; set; }

        public IEnumerable<RecipeAllViewModel> Recipes { get; set; } = new List<RecipeAllViewModel>();
    }
}
