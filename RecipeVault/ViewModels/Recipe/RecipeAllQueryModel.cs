using System.ComponentModel.DataAnnotations;

namespace RecipeVault.ViewModels.Recipe
{
    // Query + result for the recipe list page. Starts with free-text search;
    // filtering, sorting and pagination are added on top of this model.
    public class RecipeAllQueryModel
    {
        [Display(Name = "Search")]
        public string? SearchTerm { get; set; }

        public int TotalRecipes { get; set; }

        public IEnumerable<RecipeAllViewModel> Recipes { get; set; } = new List<RecipeAllViewModel>();
    }
}
