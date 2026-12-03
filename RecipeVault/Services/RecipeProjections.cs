using System.Linq.Expressions;
using RecipeVault.Models;
using RecipeVault.ViewModels.Recipe;

namespace RecipeVault.Services
{
    // One projection for every list-style recipe query, so a recipe card looks
    // the same whether it comes from the recipe list, a cuisine page or the favourites page.
    public static class RecipeProjections
    {
        public static readonly Expression<Func<Recipe, RecipeAllViewModel>> ToCard = r => new RecipeAllViewModel
        {
            Id = r.Id,
            Title = r.Title,
            ImageUrl = r.ImageUrl,
            PrepTimeMinutes = r.PrepTimeMinutes,
            Difficulty = r.Difficulty.ToString(),
            CuisineName = r.Cuisine.Name,
            AverageRating = r.Reviews.Any() ? r.Reviews.Average(rv => (double)rv.Rating) : 0,
            ReviewCount = r.Reviews.Count(),
            AuthorId = r.AuthorId
        };
    }
}
