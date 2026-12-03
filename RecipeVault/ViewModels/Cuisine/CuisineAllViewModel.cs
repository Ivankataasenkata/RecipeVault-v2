namespace RecipeVault.ViewModels.Cuisine
{
    // One cuisine card on the Cuisines page.
    public class CuisineAllViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public int RecipeCount { get; set; }

        // Image of the newest recipe in this cuisine, used as the card cover.
        public string? CoverImageUrl { get; set; }
    }
}
