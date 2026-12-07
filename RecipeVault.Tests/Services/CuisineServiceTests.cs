using RecipeVault.Services;
using RecipeVault.Tests.Helpers;
using RecipeVault.ViewModels.Cuisine;

namespace RecipeVault.Tests.Services
{
    public class CuisineServiceTests
    {
        [Fact]
        public async Task AllAsync_ReturnsCuisinesAlphabeticallyWithRecipeCounts()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new CuisineService(dbContext);

            var result = (await service.AllAsync()).ToList();

            Assert.Equal(new[] { "Bulgarian", "Italian" }, result.Select(c => c.Name));
            Assert.Equal(1, result[0].RecipeCount);
            Assert.Equal(2, result[1].RecipeCount);
        }

        [Fact]
        public async Task DetailsAsync_ExistingCuisine_IncludesItsRecipesNewestFirst()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new CuisineService(dbContext);

            var result = await service.DetailsAsync(TestDbContextFactory.ItalianCuisineId);

            Assert.NotNull(result);
            Assert.Equal("Italian", result.Name);
            Assert.Equal(new[] { "Mushroom Risotto", "Spaghetti Carbonara" }, result.Recipes.Select(r => r.Title));
        }

        [Fact]
        public async Task DetailsAsync_MissingCuisine_ReturnsNull()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new CuisineService(dbContext);

            Assert.Null(await service.DetailsAsync(9999));
        }

        [Fact]
        public async Task DropdownAsync_ReturnsIdNamePairsAlphabetically()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new CuisineService(dbContext);

            var result = await service.DropdownAsync();

            Assert.Equal(2, result.Count);
            Assert.Equal("Bulgarian", result.First().Name);
            Assert.Equal(TestDbContextFactory.BulgarianCuisineId, result.First().Id);
        }

        [Fact]
        public async Task ExistsAsync_ReflectsPresence()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new CuisineService(dbContext);

            Assert.True(await service.ExistsAsync(TestDbContextFactory.ItalianCuisineId));
            Assert.False(await service.ExistsAsync(9999));
        }

        [Fact]
        public async Task CreateAsync_TrimsNameAndBlankDescriptionBecomesNull()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new CuisineService(dbContext);

            int id = await service.CreateAsync(new CuisineFormViewModel { Name = "  French  ", Description = "   " });

            var saved = await dbContext.Cuisines.FindAsync(id);
            Assert.NotNull(saved);
            Assert.Equal("French", saved.Name);
            Assert.Null(saved.Description);
        }

        [Fact]
        public async Task GetForEditAsync_ReturnsFormOrNull()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new CuisineService(dbContext);

            var form = await service.GetForEditAsync(TestDbContextFactory.ItalianCuisineId);

            Assert.NotNull(form);
            Assert.Equal("Italian", form.Name);
            Assert.Equal("Pasta and more.", form.Description);
            Assert.Null(await service.GetForEditAsync(9999));
        }

        [Fact]
        public async Task EditAsync_UpdatesExistingCuisine()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new CuisineService(dbContext);

            bool success = await service.EditAsync(TestDbContextFactory.BulgarianCuisineId,
                new CuisineFormViewModel { Name = "Balkan", Description = "Updated" });

            Assert.True(success);
            var saved = await dbContext.Cuisines.FindAsync(TestDbContextFactory.BulgarianCuisineId);
            Assert.Equal("Balkan", saved!.Name);
            Assert.Equal("Updated", saved.Description);
        }

        [Fact]
        public async Task EditAsync_MissingCuisine_ReturnsFalse()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new CuisineService(dbContext);

            Assert.False(await service.EditAsync(9999, new CuisineFormViewModel { Name = "X" }));
        }

        [Fact]
        public async Task DeleteAsync_CuisineWithRecipes_IsRefused()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new CuisineService(dbContext);

            bool success = await service.DeleteAsync(TestDbContextFactory.ItalianCuisineId);

            Assert.False(success);
            Assert.NotNull(await dbContext.Cuisines.FindAsync(TestDbContextFactory.ItalianCuisineId));
        }

        [Fact]
        public async Task DeleteAsync_EmptyCuisine_IsRemoved()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new CuisineService(dbContext);
            int id = await service.CreateAsync(new CuisineFormViewModel { Name = "Empty" });

            bool success = await service.DeleteAsync(id);

            Assert.True(success);
            Assert.Null(await dbContext.Cuisines.FindAsync(id));
        }

        [Fact]
        public async Task DeleteAsync_MissingCuisine_ReturnsFalse()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new CuisineService(dbContext);

            Assert.False(await service.DeleteAsync(9999));
        }
    }
}
