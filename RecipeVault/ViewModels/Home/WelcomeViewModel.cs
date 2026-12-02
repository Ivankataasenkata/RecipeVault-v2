using RecipeVault.ViewModels.Recipe;

namespace RecipeVault.ViewModels.Home
{
    // Everything the public welcome / landing page needs in one round trip:
    // live numbers, the house favourites, the latest reviews and the cuisines to browse.
    public class WelcomeViewModel
    {
        public int RecipeCount { get; set; }

        public int CuisineCount { get; set; }

        public int ReviewCount { get; set; }

        public int CookCount { get; set; }

        public IEnumerable<string> Cuisines { get; set; } = new List<string>();

        public IEnumerable<RecipeAllViewModel> TopRatedRecipes { get; set; } = new List<RecipeAllViewModel>();

        public IEnumerable<ReviewTeaserViewModel> LatestReviews { get; set; } = new List<ReviewTeaserViewModel>();
    }
}
