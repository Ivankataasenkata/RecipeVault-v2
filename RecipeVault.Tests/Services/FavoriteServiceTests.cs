using RecipeVault.Services;
using RecipeVault.Tests.Helpers;

namespace RecipeVault.Tests.Services
{
    public class FavoriteServiceTests
    {
        [Fact]
        public async Task ToggleAsync_NotYetFavorite_AddsAndReturnsTrue()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new FavoriteService(dbContext);

            bool? result = await service.ToggleAsync(TestDbContextFactory.UserId, TestDbContextFactory.TaratorId);

            Assert.True(result);
            Assert.True(await service.IsFavoriteAsync(TestDbContextFactory.UserId, TestDbContextFactory.TaratorId));
            Assert.Equal(2, dbContext.Favorites.Count());
        }

        [Fact]
        public async Task ToggleAsync_AlreadyFavorite_RemovesAndReturnsFalse()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new FavoriteService(dbContext);

            bool? result = await service.ToggleAsync(TestDbContextFactory.UserId, TestDbContextFactory.CarbonaraId);

            Assert.False(result);
            Assert.False(await service.IsFavoriteAsync(TestDbContextFactory.UserId, TestDbContextFactory.CarbonaraId));
            Assert.Empty(dbContext.Favorites);
        }

        [Fact]
        public async Task ToggleAsync_MissingRecipe_ReturnsNull()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new FavoriteService(dbContext);

            Assert.Null(await service.ToggleAsync(TestDbContextFactory.UserId, 9999));
            Assert.Equal(1, dbContext.Favorites.Count());
        }

        [Fact]
        public async Task IsFavoriteAsync_IsPerUser()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new FavoriteService(dbContext);

            Assert.True(await service.IsFavoriteAsync(TestDbContextFactory.UserId, TestDbContextFactory.CarbonaraId));
            Assert.False(await service.IsFavoriteAsync(TestDbContextFactory.AdminId, TestDbContextFactory.CarbonaraId));
        }

        [Fact]
        public async Task CountForRecipeAsync_CountsAllUsers()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new FavoriteService(dbContext);
            await service.ToggleAsync(TestDbContextFactory.AdminId, TestDbContextFactory.CarbonaraId);

            Assert.Equal(2, await service.CountForRecipeAsync(TestDbContextFactory.CarbonaraId));
            Assert.Equal(0, await service.CountForRecipeAsync(TestDbContextFactory.RisottoId));
        }

        [Fact]
        public async Task MineAsync_ReturnsUsersBookmarksNewestFirst()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new FavoriteService(dbContext);
            await service.ToggleAsync(TestDbContextFactory.UserId, TestDbContextFactory.RisottoId); // added now, newer than the seed

            var result = await service.MineAsync(TestDbContextFactory.UserId);

            Assert.Equal(2, result.TotalCount);
            Assert.Equal(new[] { "Mushroom Risotto", "Spaghetti Carbonara" }, result.Recipes.Select(r => r.Title));
        }

        [Fact]
        public async Task MineAsync_UserWithoutBookmarks_IsEmpty()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new FavoriteService(dbContext);

            var result = await service.MineAsync(TestDbContextFactory.AdminId);

            Assert.Equal(0, result.TotalCount);
            Assert.Empty(result.Recipes);
        }
    }
}
