namespace RecipeVault.ViewModels.Ingredient
{
    // Ingredients page: optional name filter plus the matching rows.
    public class IngredientAllQueryModel
    {
        public string? SearchTerm { get; set; }

        public int TotalIngredients { get; set; }

        public IEnumerable<IngredientAllViewModel> Ingredients { get; set; } = new List<IngredientAllViewModel>();
    }
}
