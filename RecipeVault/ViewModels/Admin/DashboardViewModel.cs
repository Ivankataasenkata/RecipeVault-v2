namespace RecipeVault.ViewModels.Admin
{
    // Headline numbers shown on the Admin dashboard.
    public class DashboardViewModel
    {
        public int RecipeCount { get; set; }

        public int CuisineCount { get; set; }

        public int IngredientCount { get; set; }

        public int ReviewCount { get; set; }

        public int UserCount { get; set; }

        public int FavoriteCount { get; set; }
    }
}
