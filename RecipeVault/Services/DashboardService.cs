using Microsoft.EntityFrameworkCore;
using RecipeVault.Data;
using RecipeVault.Services.Interfaces;
using RecipeVault.ViewModels.Admin;

namespace RecipeVault.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext dbContext;

        public DashboardService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<DashboardViewModel> GetStatsAsync()
        {
            return new DashboardViewModel
            {
                RecipeCount = await dbContext.Recipes.CountAsync(),
                CuisineCount = await dbContext.Cuisines.CountAsync(),
                IngredientCount = await dbContext.Ingredients.CountAsync(),
                ReviewCount = await dbContext.Reviews.CountAsync(),
                UserCount = await dbContext.Users.CountAsync(),
                FavoriteCount = await dbContext.Favorites.CountAsync()
            };
        }
    }
}
