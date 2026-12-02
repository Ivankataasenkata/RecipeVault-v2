namespace RecipeVault.ViewModels.Home
{
    // A short review quote shown on the welcome page ("what cooks are saying").
    public class ReviewTeaserViewModel
    {
        public int RecipeId { get; set; }

        public string RecipeTitle { get; set; } = null!;

        public string AuthorName { get; set; } = null!;

        public int Rating { get; set; }

        public string? Comment { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}
