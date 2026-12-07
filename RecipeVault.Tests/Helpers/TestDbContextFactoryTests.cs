using RecipeVault.Tests.Helpers;

namespace RecipeVault.Tests.Helpers
{
    public class TestDbContextFactoryTests
    {
        [Fact]
        public void CreateSeeded_ContainsTheExpectedRows()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();

            Assert.Equal(2, dbContext.Users.Count());
            Assert.Equal(2, dbContext.Cuisines.Count());
            Assert.Equal(4, dbContext.Ingredients.Count());
            Assert.Equal(3, dbContext.Recipes.Count());
            Assert.Equal(3, dbContext.RecipeIngredients.Count());
            Assert.Equal(3, dbContext.Reviews.Count());
            Assert.Equal(1, dbContext.Favorites.Count());
        }

        [Fact]
        public void CreateSeeded_EachCallGetsItsOwnDatabase()
        {
            using var first = TestDbContextFactory.CreateSeeded();
            using var second = TestDbContextFactory.CreateEmpty();

            Assert.Equal(3, first.Recipes.Count());
            Assert.Empty(second.Recipes);
        }
    }
}
