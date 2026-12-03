using Microsoft.EntityFrameworkCore;
using RecipeVault.Data;
using RecipeVault.Models;
using RecipeVault.Services.Interfaces;
using RecipeVault.ViewModels.Favorite;

namespace RecipeVault.Services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly ApplicationDbContext dbContext;

        public FavoriteService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<bool?> ToggleAsync(string userId, int recipeId)
        {
            bool recipeExists = await dbContext.Recipes.AnyAsync(r => r.Id == recipeId);
            if (!recipeExists)
            {
                return null;
            }

            var existing = await dbContext.Favorites
                .FirstOrDefaultAsync(f => f.UserId == userId && f.RecipeId == recipeId);

            if (existing != null)
            {
                dbContext.Favorites.Remove(existing);
                await dbContext.SaveChangesAsync();
                return false;
            }

            dbContext.Favorites.Add(new Favorite
            {
                UserId = userId,
                RecipeId = recipeId,
                AddedOn = DateTime.UtcNow
            });
            await dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> IsFavoriteAsync(string userId, int recipeId)
        {
            return await dbContext.Favorites.AnyAsync(f => f.UserId == userId && f.RecipeId == recipeId);
        }

        public async Task<int> CountForRecipeAsync(int recipeId)
        {
            return await dbContext.Favorites.CountAsync(f => f.RecipeId == recipeId);
        }

        public async Task<FavoriteListViewModel> MineAsync(string userId)
        {
            var recipes = await dbContext.Favorites
                .AsNoTracking()
                .Where(f => f.UserId == userId)
                .OrderByDescending(f => f.AddedOn)
                .Select(f => f.Recipe)
                .Select(RecipeProjections.ToCard)
                .ToListAsync();

            return new FavoriteListViewModel
            {
                TotalCount = recipes.Count,
                Recipes = recipes
            };
        }
    }
}
