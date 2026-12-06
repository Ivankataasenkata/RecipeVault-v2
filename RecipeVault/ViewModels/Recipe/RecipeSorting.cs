using System.ComponentModel.DataAnnotations;

namespace RecipeVault.ViewModels.Recipe
{
    // Sort orders offered on the recipe list page.
    public enum RecipeSorting
    {
        [Display(Name = "Newest first")]
        Newest = 0,

        [Display(Name = "Oldest first")]
        Oldest = 1,

        [Display(Name = "Title A–Z")]
        TitleAsc = 2,

        [Display(Name = "Highest rated")]
        HighestRated = 3,

        [Display(Name = "Quickest to cook")]
        Quickest = 4
    }
}
