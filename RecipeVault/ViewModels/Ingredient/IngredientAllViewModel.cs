namespace RecipeVault.ViewModels.Ingredient
{
    // One row in the ingredients table.
    public class IngredientAllViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        // How many recipes use this ingredient.
        public int RecipeCount { get; set; }
    }
}
