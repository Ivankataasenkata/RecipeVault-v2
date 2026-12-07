using Microsoft.EntityFrameworkCore;
using RecipeVault.Data;
using RecipeVault.Models;
using RecipeVault.Services;
using RecipeVault.Tests.Helpers;
using RecipeVault.ViewModels.Recipe;

namespace RecipeVault.Tests.Services
{
    public class RecipeServiceTests
    {
        private static RecipeFormViewModel ValidForm(string title = "New Dish") => new RecipeFormViewModel
        {
            Title = title,
            Description = "A description long enough to pass.",
            Instructions = "Instructions that are definitely long enough.",
            PrepTimeMinutes = 10,
            Servings = 2,
            Difficulty = Difficulty.Easy,
            ImageUrl = "https://example.com/dish.jpg",
            CuisineId = TestDbContextFactory.ItalianCuisineId
        };

        private static async Task AddExtraRecipesAsync(ApplicationDbContext dbContext, int count)
        {
            for (int i = 0; i < count; i++)
            {
                dbContext.Recipes.Add(new Recipe
                {
                    Title = $"Extra {i:00}",
                    Description = "Extra description text.",
                    Instructions = "Extra instructions text that is long enough.",
                    PrepTimeMinutes = 5,
                    Servings = 1,
                    Difficulty = Difficulty.Easy,
                    CuisineId = TestDbContextFactory.ItalianCuisineId,
                    CreatedOn = new DateTime(2026, 2, 1).AddDays(i)
                });
            }

            await dbContext.SaveChangesAsync();
        }

        // ---------- GetAllAsync: search ----------

        [Fact]
        public async Task GetAllAsync_WithoutFilters_ReturnsAllRecipesNewestFirst()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new RecipeService(dbContext);

            var result = await service.GetAllAsync(new RecipeAllQueryModel());

            Assert.Equal(3, result.TotalRecipes);
            Assert.Equal(new[] { "Mushroom Risotto", "Tarator", "Spaghetti Carbonara" }, result.Recipes.Select(r => r.Title));
            Assert.Equal(2, result.Cuisines.Count());
        }

        [Theory]
        [InlineData("carbonara", 1)]   // title
        [InlineData("yogurt", 1)]      // description
        [InlineData("italian", 2)]     // cuisine name
        [InlineData("eggs", 1)]        // ingredient name
        [InlineData("nothing-like-this", 0)]
        public async Task GetAllAsync_SearchTerm_MatchesTitleDescriptionCuisineAndIngredients(string term, int expected)
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new RecipeService(dbContext);

            var result = await service.GetAllAsync(new RecipeAllQueryModel { SearchTerm = term });

            Assert.Equal(expected, result.TotalRecipes);
        }

        [Fact]
        public async Task GetAllAsync_SearchTerm_IsTrimmedAndEchoedBack()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new RecipeService(dbContext);

            var result = await service.GetAllAsync(new RecipeAllQueryModel { SearchTerm = "  tarator  " });

            Assert.Equal("tarator", result.SearchTerm);
            Assert.Single(result.Recipes);
        }

        // ---------- GetAllAsync: filters ----------

        [Fact]
        public async Task GetAllAsync_CuisineFilter_ReturnsOnlyThatCuisine()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new RecipeService(dbContext);

            var result = await service.GetAllAsync(new RecipeAllQueryModel { CuisineId = TestDbContextFactory.BulgarianCuisineId });

            Assert.Single(result.Recipes);
            Assert.Equal("Tarator", result.Recipes.First().Title);
        }

        [Fact]
        public async Task GetAllAsync_DifficultyFilter_ReturnsOnlyThatDifficulty()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new RecipeService(dbContext);

            var result = await service.GetAllAsync(new RecipeAllQueryModel { Difficulty = Difficulty.Hard });

            Assert.Single(result.Recipes);
            Assert.Equal("Mushroom Risotto", result.Recipes.First().Title);
        }

        [Fact]
        public async Task GetAllAsync_CombinedFilters_AreAllApplied()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new RecipeService(dbContext);

            var result = await service.GetAllAsync(new RecipeAllQueryModel
            {
                CuisineId = TestDbContextFactory.ItalianCuisineId,
                Difficulty = Difficulty.Easy
            });

            Assert.Equal(0, result.TotalRecipes);
            Assert.Empty(result.Recipes);
        }

        // ---------- GetAllAsync: sorting ----------

        [Fact]
        public async Task GetAllAsync_SortOldest_ReturnsOldestFirst()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new RecipeService(dbContext);

            var result = await service.GetAllAsync(new RecipeAllQueryModel { Sorting = RecipeSorting.Oldest });

            Assert.Equal("Spaghetti Carbonara", result.Recipes.First().Title);
        }

        [Fact]
        public async Task GetAllAsync_SortTitleAsc_ReturnsAlphabetical()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new RecipeService(dbContext);

            var result = await service.GetAllAsync(new RecipeAllQueryModel { Sorting = RecipeSorting.TitleAsc });

            Assert.Equal(new[] { "Mushroom Risotto", "Spaghetti Carbonara", "Tarator" }, result.Recipes.Select(r => r.Title));
        }

        [Fact]
        public async Task GetAllAsync_SortHighestRated_PutsBestAverageFirstAndUnreviewedLast()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new RecipeService(dbContext);

            var result = await service.GetAllAsync(new RecipeAllQueryModel { Sorting = RecipeSorting.HighestRated });

            var titles = result.Recipes.Select(r => r.Title).ToList();
            Assert.Equal("Spaghetti Carbonara", titles[0]); // 4.5
            Assert.Equal("Tarator", titles[1]);             // 3.0
            Assert.Equal("Mushroom Risotto", titles[2]);    // no reviews
        }

        [Fact]
        public async Task GetAllAsync_SortQuickest_OrdersByPrepTime()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new RecipeService(dbContext);

            var result = await service.GetAllAsync(new RecipeAllQueryModel { Sorting = RecipeSorting.Quickest });

            Assert.Equal(new[] { 15, 25, 50 }, result.Recipes.Select(r => r.PrepTimeMinutes));
        }

        // ---------- GetAllAsync: pagination ----------

        [Fact]
        public async Task GetAllAsync_FirstPage_HasRecipesPerPageItemsAndFullTotal()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            await AddExtraRecipesAsync(dbContext, 5); // 8 in total
            var service = new RecipeService(dbContext);

            var result = await service.GetAllAsync(new RecipeAllQueryModel { CurrentPage = 1 });

            Assert.Equal(8, result.TotalRecipes);
            Assert.Equal(RecipeAllQueryModel.RecipesPerPage, result.Recipes.Count());
            Assert.Equal(2, result.TotalPages);
        }

        [Fact]
        public async Task GetAllAsync_SecondPage_HasTheRemainingItems()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            await AddExtraRecipesAsync(dbContext, 5);
            var service = new RecipeService(dbContext);

            var result = await service.GetAllAsync(new RecipeAllQueryModel { CurrentPage = 2 });

            Assert.Equal(2, result.Recipes.Count());
            Assert.Equal(2, result.CurrentPage);
        }

        [Theory]
        [InlineData(0, 1)]
        [InlineData(-5, 1)]
        [InlineData(99, 2)]
        public async Task GetAllAsync_PageOutOfRange_IsClampedIntoRange(int requested, int expected)
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            await AddExtraRecipesAsync(dbContext, 5);
            var service = new RecipeService(dbContext);

            var result = await service.GetAllAsync(new RecipeAllQueryModel { CurrentPage = requested });

            Assert.Equal(expected, result.CurrentPage);
            Assert.NotEmpty(result.Recipes);
        }

        // ---------- Latest / top rated / welcome ----------

        [Fact]
        public async Task GetLatestAsync_ReturnsNewestLimitedToCount()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new RecipeService(dbContext);

            var result = (await service.GetLatestAsync(2)).ToList();

            Assert.Equal(2, result.Count);
            Assert.Equal("Mushroom Risotto", result[0].Title);
            Assert.Equal("Tarator", result[1].Title);
        }

        [Fact]
        public async Task GetTopRatedAsync_ReturnsBestAverageFirst()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new RecipeService(dbContext);

            var result = (await service.GetTopRatedAsync(1)).Single();

            Assert.Equal(TestDbContextFactory.CarbonaraId, result.Id);
            Assert.Equal(4.5, result.AverageRating);
            Assert.Equal(2, result.ReviewCount);
        }

        [Fact]
        public async Task GetWelcomeAsync_FillsCountsCuisinesAndTeasers()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new RecipeService(dbContext);

            var result = await service.GetWelcomeAsync(topRatedCount: 2, reviewCount: 5);

            Assert.Equal(3, result.RecipeCount);
            Assert.Equal(2, result.CuisineCount);
            Assert.Equal(3, result.ReviewCount);
            Assert.Equal(2, result.CookCount);
            Assert.Equal(new[] { "Bulgarian", "Italian" }, result.Cuisines);
            Assert.Equal(2, result.TopRatedRecipes.Count());
            // Only reviews with a comment are shown as teasers (2 of the 3 seeded reviews).
            Assert.Equal(2, result.LatestReviews.Count());
            Assert.Equal("Fine", result.LatestReviews.First().Comment);
        }

        // ---------- Details ----------

        [Fact]
        public async Task GetDetailsAsync_ExistingRecipe_MapsEverything()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new RecipeService(dbContext);

            var result = await service.GetDetailsAsync(TestDbContextFactory.CarbonaraId);

            Assert.NotNull(result);
            Assert.Equal("Spaghetti Carbonara", result.Title);
            Assert.Equal("Italian", result.CuisineName);
            Assert.Equal("Medium", result.Difficulty);
            Assert.Equal("Admin", result.AuthorName);
            Assert.Equal(TestDbContextFactory.AdminId, result.AuthorId);
            Assert.Equal(new[] { "500 g Spaghetti", "3 Eggs" }, result.Ingredients);
            Assert.Equal(4.5, result.AverageRating);
            Assert.Equal(1, result.FavoriteCount);
            Assert.Equal(2, result.Reviews.Count);
            Assert.Equal(4, result.Reviews.First().Rating); // newest review first
        }

        [Fact]
        public async Task GetDetailsAsync_RecipeWithoutAuthor_UsesFallbackName()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var recipe = await dbContext.Recipes.FindAsync(TestDbContextFactory.RisottoId);
            recipe!.AuthorId = null;
            await dbContext.SaveChangesAsync();
            var service = new RecipeService(dbContext);

            var result = await service.GetDetailsAsync(TestDbContextFactory.RisottoId);

            Assert.NotNull(result);
            Assert.Equal("RecipeVault", result.AuthorName);
            Assert.Equal(0, result.AverageRating);
            Assert.Empty(result.Ingredients);
        }

        [Fact]
        public async Task GetDetailsAsync_MissingRecipe_ReturnsNull()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new RecipeService(dbContext);

            Assert.Null(await service.GetDetailsAsync(9999));
        }

        // ---------- Forms ----------

        [Fact]
        public async Task GetEmptyFormAsync_HasCuisinesAlphabetically()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new RecipeService(dbContext);

            var form = await service.GetEmptyFormAsync();

            Assert.Equal(new[] { "Bulgarian", "Italian" }, form.Cuisines.Select(c => c.Name));
        }

        [Fact]
        public async Task GetForEditAsync_ExistingRecipe_PrefillsFormWithCuisines()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new RecipeService(dbContext);

            var form = await service.GetForEditAsync(TestDbContextFactory.TaratorId);

            Assert.NotNull(form);
            Assert.Equal("Tarator", form.Title);
            Assert.Equal(Difficulty.Easy, form.Difficulty);
            Assert.Equal(TestDbContextFactory.BulgarianCuisineId, form.CuisineId);
            Assert.Equal(2, form.Cuisines.Count);
        }

        [Fact]
        public async Task GetForEditAsync_MissingRecipe_ReturnsNull()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new RecipeService(dbContext);

            Assert.Null(await service.GetForEditAsync(9999));
        }

        [Fact]
        public async Task GetAuthorIdAsync_ReturnsAuthorOrNull()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new RecipeService(dbContext);

            Assert.Equal(TestDbContextFactory.UserId, await service.GetAuthorIdAsync(TestDbContextFactory.TaratorId));
            Assert.Null(await service.GetAuthorIdAsync(9999));
        }

        // ---------- Create / Edit / Delete ----------

        [Fact]
        public async Task CreateAsync_AddsRecipeWithAuthorAndReturnsId()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new RecipeService(dbContext);

            int id = await service.CreateAsync(ValidForm("Brand New"), TestDbContextFactory.UserId);

            var saved = await dbContext.Recipes.FindAsync(id);
            Assert.NotNull(saved);
            Assert.Equal("Brand New", saved.Title);
            Assert.Equal(TestDbContextFactory.UserId, saved.AuthorId);
            Assert.Equal(Difficulty.Easy, saved.Difficulty);
            Assert.True(saved.CreatedOn > DateTime.UtcNow.AddMinutes(-1));
            Assert.Equal(4, await dbContext.Recipes.CountAsync());
        }

        [Fact]
        public async Task EditAsync_ExistingRecipe_UpdatesFieldsAndKeepsAuthor()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new RecipeService(dbContext);
            var form = ValidForm("Tarator Deluxe");
            form.CuisineId = TestDbContextFactory.ItalianCuisineId;
            form.Difficulty = Difficulty.Hard;

            bool success = await service.EditAsync(TestDbContextFactory.TaratorId, form);

            Assert.True(success);
            var saved = await dbContext.Recipes.FindAsync(TestDbContextFactory.TaratorId);
            Assert.Equal("Tarator Deluxe", saved!.Title);
            Assert.Equal(Difficulty.Hard, saved.Difficulty);
            Assert.Equal(TestDbContextFactory.ItalianCuisineId, saved.CuisineId);
            Assert.Equal(TestDbContextFactory.UserId, saved.AuthorId);
        }

        [Fact]
        public async Task EditAsync_MissingRecipe_ReturnsFalse()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new RecipeService(dbContext);

            Assert.False(await service.EditAsync(9999, ValidForm()));
        }

        [Fact]
        public async Task DeleteAsync_ExistingRecipe_RemovesIt()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new RecipeService(dbContext);

            bool success = await service.DeleteAsync(TestDbContextFactory.RisottoId);

            Assert.True(success);
            Assert.Null(await dbContext.Recipes.FindAsync(TestDbContextFactory.RisottoId));
            Assert.Equal(2, await dbContext.Recipes.CountAsync());
        }

        [Fact]
        public async Task DeleteAsync_MissingRecipe_ReturnsFalse()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var service = new RecipeService(dbContext);

            Assert.False(await service.DeleteAsync(9999));
        }
    }
}
