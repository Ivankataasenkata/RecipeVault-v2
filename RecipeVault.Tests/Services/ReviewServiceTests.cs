using RecipeVault.Services;
using RecipeVault.Tests.Helpers;
using RecipeVault.ViewModels.Recipe;

namespace RecipeVault.Tests.Services
{
    public class ReviewServiceTests
    {
        [Fact]
        public async Task ByRecipeAsync_ReturnsReviewsNewestFirst()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new ReviewService(dbContext);

            var result = (await service.ByRecipeAsync(TestDbContextFactory.CarbonaraId)).ToList();

            Assert.Equal(2, result.Count);
            Assert.Equal(4, result[0].Rating);
            Assert.Equal(5, result[1].Rating);
            Assert.Equal("Ivan", result[1].AuthorName);
        }

        [Fact]
        public async Task ByRecipeAsync_RecipeWithoutReviews_ReturnsEmpty()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new ReviewService(dbContext);

            Assert.Empty(await service.ByRecipeAsync(TestDbContextFactory.RisottoId));
        }

        [Fact]
        public async Task AddAsync_ExistingRecipe_SavesReviewAndChangesAverage()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new ReviewService(dbContext);

            bool success = await service.AddAsync(
                new ReviewFormViewModel { RecipeId = TestDbContextFactory.RisottoId, Rating = 2, Comment = "  Meh  " },
                TestDbContextFactory.UserId, "Ivan");

            Assert.True(success);
            var saved = dbContext.Reviews.Single(r => r.RecipeId == TestDbContextFactory.RisottoId);
            Assert.Equal(2, saved.Rating);
            Assert.Equal("Meh", saved.Comment);
            Assert.Equal(TestDbContextFactory.UserId, saved.UserId);

            var details = await new RecipeService(dbContext).GetDetailsAsync(TestDbContextFactory.RisottoId);
            Assert.Equal(2, details!.AverageRating);
        }

        [Fact]
        public async Task AddAsync_BlankComment_IsStoredAsNull()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new ReviewService(dbContext);

            await service.AddAsync(new ReviewFormViewModel { RecipeId = TestDbContextFactory.RisottoId, Rating = 4, Comment = "   " },
                TestDbContextFactory.UserId, "Ivan");

            Assert.Null(dbContext.Reviews.Single(r => r.RecipeId == TestDbContextFactory.RisottoId).Comment);
        }

        [Fact]
        public async Task AddAsync_MissingRecipe_ReturnsFalse()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new ReviewService(dbContext);

            Assert.False(await service.AddAsync(new ReviewFormViewModel { RecipeId = 9999, Rating = 5 }, TestDbContextFactory.UserId, "Ivan"));
            Assert.Equal(3, dbContext.Reviews.Count());
        }

        [Fact]
        public async Task GetOwnershipAsync_ReturnsAuthorAndRecipeOrNull()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new ReviewService(dbContext);

            var ownership = await service.GetOwnershipAsync(1);

            Assert.NotNull(ownership);
            Assert.Equal(TestDbContextFactory.UserId, ownership.UserId);
            Assert.Equal(TestDbContextFactory.CarbonaraId, ownership.RecipeId);
            Assert.Null(await service.GetOwnershipAsync(9999));
        }

        [Fact]
        public async Task DeleteAsync_RemovesReviewOrReturnsFalse()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new ReviewService(dbContext);

            Assert.True(await service.DeleteAsync(1));
            Assert.Equal(2, dbContext.Reviews.Count());
            Assert.False(await service.DeleteAsync(1));
        }
    }
}
