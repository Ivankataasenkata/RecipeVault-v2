using System.ComponentModel.DataAnnotations;

using static RecipeVault.Common.ValidationConstants;

namespace RecipeVault.ViewModels.Ingredient
{
    // Create / edit form for an ingredient (used by administrators).
    public class IngredientFormViewModel
    {
        [Required]
        [StringLength(IngredientNameMaxLength, MinimumLength = IngredientNameMinLength)]
        public string Name { get; set; } = null!;
    }
}
