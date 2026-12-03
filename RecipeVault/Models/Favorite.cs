using System.ComponentModel.DataAnnotations.Schema;

namespace RecipeVault.Models
{
    // Many-to-many link between users and the recipes they have bookmarked.
    // The composite key (UserId, RecipeId) is configured in ApplicationDbContext,
    // so a user can favourite a given recipe only once.
    public class Favorite
    {
        public string UserId { get; set; } = null!;

        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser User { get; set; } = null!;

        public int RecipeId { get; set; }

        [ForeignKey(nameof(RecipeId))]
        public virtual Recipe Recipe { get; set; } = null!;

        public DateTime AddedOn { get; set; }
    }
}
