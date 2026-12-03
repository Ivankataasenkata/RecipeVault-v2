using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

using static RecipeVault.Common.ValidationConstants;

namespace RecipeVault.Models
{
    // Application user: extends the built-in IdentityUser with a display name
    // and navigation properties to the content the user has created.
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [MaxLength(UserDisplayNameMaxLength)]
        public string DisplayName { get; set; } = null!;

        public virtual ICollection<Recipe> Recipes { get; set; } = new HashSet<Recipe>();

        public virtual ICollection<Review> Reviews { get; set; } = new HashSet<Review>();

        public virtual ICollection<Favorite> Favorites { get; set; } = new HashSet<Favorite>();
    }
}
