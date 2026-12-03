using RecipeVault.ViewModels.Recipe;

namespace RecipeVault.ViewModels.Cuisine
{
    // A cuisine together with all of its recipes (shown as cards).
    public class CuisineDetailsViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public IEnumerable<RecipeAllViewModel> Recipes { get; set; } = new List<RecipeAllViewModel>();
    }
}
