using RecipeVault.Services;
using RecipeVault.Tests.Helpers;
using RecipeVault.ViewModels.Ingredient;

namespace RecipeVault.Tests.Services
{
    public class IngredientServiceTests
    {
        [Fact]
        public async Task AllAsync_NoFilter_ReturnsAllAlphabeticallyWithUsageCounts()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new IngredientService(dbContext);

            var result = await service.AllAsync(null);

            Assert.Equal(4, result.TotalIngredients);
            Assert.Equal(new[] { "Eggs", "Saffron", "Spaghetti", "Yogurt" }, result.Ingredients.Select(i => i.Name));
            Assert.Equal(1, result.Ingredients.First(i => i.Name == "Eggs").RecipeCount);
            Assert.Equal(0, result.Ingredients.First(i => i.Name == "Saffron").RecipeCount);
        }

        [Fact]
        public async Task AllAsync_WithFilter_MatchesPartOfTheNameAndEchoesTrimmedTerm()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new IngredientService(dbContext);

            var result = await service.AllAsync("  AG  ");

            Assert.Equal("AG", result.SearchTerm);
            Assert.Equal(1, result.TotalIngredients);
            Assert.Equal("Spaghetti", result.Ingredients.Single().Name);
        }

        [Fact]
        public async Task ExistsAsync_And_ExistsByNameAsync_ReflectPresence()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new IngredientService(dbContext);

            Assert.True(await service.ExistsAsync(TestDbContextFactory.EggsId));
            Assert.False(await service.ExistsAsync(9999));
            Assert.True(await service.ExistsByNameAsync(" eGGs "));
            Assert.False(await service.ExistsByNameAsync("Truffle"));
        }

        [Fact]
        public async Task CreateAsync_TrimsNameAndReturnsId()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new IngredientService(dbContext);

            int id = await service.CreateAsync(new IngredientFormViewModel { Name = "  Basil " });

            var saved = await dbContext.Ingredients.FindAsync(id);
            Assert.Equal("Basil", saved!.Name);
        }

        [Fact]
        public async Task GetForEditAsync_ReturnsFormOrNull()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new IngredientService(dbContext);

            var form = await service.GetForEditAsync(TestDbContextFactory.YogurtId);

            Assert.Equal("Yogurt", form!.Name);
            Assert.Null(await service.GetForEditAsync(9999));
        }

        [Fact]
        public async Task EditAsync_UpdatesNameOrReturnsFalse()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new IngredientService(dbContext);

            Assert.True(await service.EditAsync(TestDbContextFactory.YogurtId, new IngredientFormViewModel { Name = "Greek yogurt" }));
            Assert.Equal("Greek yogurt", (await dbContext.Ingredients.FindAsync(TestDbContextFactory.YogurtId))!.Name);
            Assert.False(await service.EditAsync(9999, new IngredientFormViewModel { Name = "X" }));
        }

        [Fact]
        public async Task DeleteAsync_IngredientInUse_IsRefused()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new IngredientService(dbContext);

            Assert.False(await service.DeleteAsync(TestDbContextFactory.EggsId));
            Assert.NotNull(await dbContext.Ingredients.FindAsync(TestDbContextFactory.EggsId));
        }

        [Fact]
        public async Task DeleteAsync_UnusedIngredient_IsRemoved()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new IngredientService(dbContext);

            Assert.True(await service.DeleteAsync(TestDbContextFactory.UnusedIngredientId));
            Assert.Null(await dbContext.Ingredients.FindAsync(TestDbContextFactory.UnusedIngredientId));
        }

        [Fact]
        public async Task DeleteAsync_MissingIngredient_ReturnsFalse()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new IngredientService(dbContext);

            Assert.False(await service.DeleteAsync(9999));
        }
    }
}
