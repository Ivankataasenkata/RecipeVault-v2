using System.ComponentModel.DataAnnotations;
using RecipeVault.Models;

namespace RecipeVault.ViewModels.Recipe
{
    // Query + result for the recipe list page. The GET form binds the filter
    // properties; the service fills in the page of recipes and the totals.
    public class RecipeAllQueryModel
    {
        public const int RecipesPerPage = 6;

        [Display(Name = "Search")]
        public string? SearchTerm { get; set; }

        [Display(Name = "Cuisine")]
        public int? CuisineId { get; set; }

        [Display(Name = "Difficulty")]
        public Difficulty? Difficulty { get; set; }

        [Display(Name = "Sort by")]
        public RecipeSorting Sorting { get; set; } = RecipeSorting.Newest;

        public int CurrentPage { get; set; } = 1;

        public int TotalRecipes { get; set; }

        public int TotalPages => (int)Math.Ceiling(TotalRecipes / (double)RecipesPerPage);

        // True when any filter besides the default sort order is active.
        public bool IsFiltered =>
            !string.IsNullOrEmpty(SearchTerm) || CuisineId.HasValue || Difficulty.HasValue;

        public IEnumerable<RecipeAllViewModel> Recipes { get; set; } = new List<RecipeAllViewModel>();

        public IEnumerable<CuisineDropdownViewModel> Cuisines { get; set; } = new List<CuisineDropdownViewModel>();
    }
}
