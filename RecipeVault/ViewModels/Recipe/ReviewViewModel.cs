namespace RecipeVault.ViewModels.Recipe
{
    // One review as shown in the details page list.
    public class ReviewViewModel
    {
        public int Id { get; set; }

        public string AuthorName { get; set; } = null!;

        // Id of the registered user who wrote it (null for seeded reviews);
        // the view uses it to show the Delete button only to the author or an administrator.
        public string? UserId { get; set; }

        public int Rating { get; set; }

        public string? Comment { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}
