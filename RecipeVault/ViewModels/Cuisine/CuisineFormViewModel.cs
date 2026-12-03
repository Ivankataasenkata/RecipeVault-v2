using System.ComponentModel.DataAnnotations;

using static RecipeVault.Common.ValidationConstants;

namespace RecipeVault.ViewModels.Cuisine
{
    // Create / edit form for a cuisine (used by administrators).
    public class CuisineFormViewModel
    {
        [Required]
        [StringLength(CuisineNameMaxLength, MinimumLength = CuisineNameMinLength)]
        public string Name { get; set; } = null!;

        [MaxLength(CuisineDescriptionMaxLength)]
        public string? Description { get; set; }
    }
}
