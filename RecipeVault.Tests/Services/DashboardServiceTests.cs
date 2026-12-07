using RecipeVault.Services;
using RecipeVault.Tests.Helpers;

namespace RecipeVault.Tests.Services
{
    public class DashboardServiceTests
    {
        [Fact]
        public async Task GetStatsAsync_CountsEveryTable()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new DashboardService(dbContext);

            var stats = await service.GetStatsAsync();

            Assert.Equal(3, stats.RecipeCount);
            Assert.Equal(2, stats.CuisineCount);
            Assert.Equal(4, stats.IngredientCount);
            Assert.Equal(3, stats.ReviewCount);
            Assert.Equal(2, stats.UserCount);
            Assert.Equal(1, stats.FavoriteCount);
        }

        [Fact]
        public async Task GetStatsAsync_EmptyDatabase_IsAllZero()
        {
            using var dbContext = TestDbContextFactory.CreateEmpty();
            var service = new DashboardService(dbContext);

            var stats = await service.GetStatsAsync();

            Assert.Equal(0, stats.RecipeCount + stats.CuisineCount + stats.IngredientCount + stats.ReviewCount + stats.UserCount + stats.FavoriteCount);
        }
    }
}
