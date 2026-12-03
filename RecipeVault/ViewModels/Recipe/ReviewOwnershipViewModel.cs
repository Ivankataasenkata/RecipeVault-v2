namespace RecipeVault.ViewModels.Recipe
{
    // Minimal data the ReviewController needs to decide whether a user may delete a review.
    public class ReviewOwnershipViewModel
    {
        public int Id { get; set; }

        public int RecipeId { get; set; }

        public string? UserId { get; set; }
    }
}
