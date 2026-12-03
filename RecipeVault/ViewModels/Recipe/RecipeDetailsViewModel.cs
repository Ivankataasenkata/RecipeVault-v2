namespace RecipeVault.ViewModels.Recipe
{
    public class RecipeDetailsViewModel
    {
        public int Id  { get; set; }

        public string Title  { get; set; } = null!;

        public string Description  { get; set; } = null!;

        public string Instructions  { get; set; } = null!;

        public int PrepTimeMinutes  { get; set; }

        public int Servings  { get; set; }

        public string Difficulty  { get; set; } = null!;

        public string? ImageUrl  { get; set; }

        public DateTime CreatedOn  { get; set; }

        public string CuisineName  { get; set; } = null!;

        // Owner of the recipe; the view uses AuthorId to decide whether to show Edit/Delete.
        public string? AuthorId { get; set; }

        public string AuthorName { get; set; } = null!;

        public ICollection<string> Ingredients  { get; set; } = new List<string>();

        public double AverageRating { get; set; }

        // How many users bookmarked the recipe, and whether the current one did (set by the controller).
        public int FavoriteCount { get; set; }

        public bool IsFavorite { get; set; }

        public ICollection<ReviewViewModel> Reviews { get; set; } = new List<ReviewViewModel>();
    }
}