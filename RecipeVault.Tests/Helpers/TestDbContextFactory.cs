using Microsoft.EntityFrameworkCore;
using RecipeVault.Data;
using RecipeVault.Models;

namespace RecipeVault.Tests.Helpers
{
    // Builds an ApplicationDbContext on the EF Core in-memory provider. Every call uses a
    // fresh database name, so tests never see each other's data. EnsureCreated() is NOT
    // called on purpose: it would also apply the HasData() seed from OnModelCreating, and
    // the tests want the small, predictable data set below instead.
    public static class TestDbContextFactory
    {
        public const string AdminId = "admin-id";
        public const string UserId = "user-id";

        public const int ItalianCuisineId = 1;
        public const int BulgarianCuisineId = 2;

        public const int CarbonaraId = 1;   // Italian, Medium, 25 min, by admin, 2 reviews (avg 4.5), 1 favourite
        public const int TaratorId = 2;     // Bulgarian, Easy, 15 min, by user, 1 review (3)
        public const int RisottoId = 3;     // Italian, Hard, 50 min, by admin, no reviews, no ingredients

        public const int SpaghettiId = 1;
        public const int EggsId = 2;
        public const int YogurtId = 3;
        public const int UnusedIngredientId = 4;

        public static ApplicationDbContext CreateEmpty()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        public static ApplicationDbContext CreateSeeded()
        {
            var dbContext = CreateEmpty();

            dbContext.Users.AddRange(
                new ApplicationUser { Id = AdminId, UserName = "admin@test.com", Email = "admin@test.com", DisplayName = "Admin" },
                new ApplicationUser { Id = UserId, UserName = "ivan@test.com", Email = "ivan@test.com", DisplayName = "Ivan" });

            dbContext.Cuisines.AddRange(
                new Cuisine { Id = ItalianCuisineId, Name = "Italian", Description = "Pasta and more." },
                new Cuisine { Id = BulgarianCuisineId, Name = "Bulgarian" });

            dbContext.Ingredients.AddRange(
                new Ingredient { Id = SpaghettiId, Name = "Spaghetti" },
                new Ingredient { Id = EggsId, Name = "Eggs" },
                new Ingredient { Id = YogurtId, Name = "Yogurt" },
                new Ingredient { Id = UnusedIngredientId, Name = "Saffron" });

            dbContext.Recipes.AddRange(
                new Recipe
                {
                    Id = CarbonaraId,
                    Title = "Spaghetti Carbonara",
                    Description = "Roman pasta with eggs and bacon.",
                    Instructions = "Boil pasta, fry bacon, mix with eggs off the heat.",
                    PrepTimeMinutes = 25,
                    Servings = 4,
                    Difficulty = Difficulty.Medium,
                    CuisineId = ItalianCuisineId,
                    AuthorId = AdminId,
                    CreatedOn = new DateTime(2026, 1, 1)
                },
                new Recipe
                {
                    Id = TaratorId,
                    Title = "Tarator",
                    Description = "Cold yogurt soup with cucumber.",
                    Instructions = "Mix yogurt with water, add cucumber and garlic, chill.",
                    PrepTimeMinutes = 15,
                    Servings = 4,
                    Difficulty = Difficulty.Easy,
                    CuisineId = BulgarianCuisineId,
                    AuthorId = UserId,
                    CreatedOn = new DateTime(2026, 1, 2)
                },
                new Recipe
                {
                    Id = RisottoId,
                    Title = "Mushroom Risotto",
                    Description = "Creamy rice with mushrooms.",
                    Instructions = "Toast rice, add stock slowly, fold in mushrooms.",
                    PrepTimeMinutes = 50,
                    Servings = 2,
                    Difficulty = Difficulty.Hard,
                    CuisineId = ItalianCuisineId,
                    AuthorId = AdminId,
                    CreatedOn = new DateTime(2026, 1, 3)
                });

            dbContext.RecipeIngredients.AddRange(
                new RecipeIngredient { RecipeId = CarbonaraId, IngredientId = SpaghettiId, Quantity = "500 g" },
                new RecipeIngredient { RecipeId = CarbonaraId, IngredientId = EggsId, Quantity = "3" },
                new RecipeIngredient { RecipeId = TaratorId, IngredientId = YogurtId, Quantity = "500 g" });

            dbContext.Reviews.AddRange(
                new Review { Id = 1, RecipeId = CarbonaraId, UserId = UserId, AuthorName = "Ivan", Rating = 5, Comment = "Great", CreatedOn = new DateTime(2026, 1, 10) },
                new Review { Id = 2, RecipeId = CarbonaraId, UserId = AdminId, AuthorName = "Admin", Rating = 4, Comment = null, CreatedOn = new DateTime(2026, 1, 11) },
                new Review { Id = 3, RecipeId = TaratorId, UserId = UserId, AuthorName = "Ivan", Rating = 3, Comment = "Fine", CreatedOn = new DateTime(2026, 1, 12) });

            dbContext.Favorites.Add(
                new Favorite { UserId = UserId, RecipeId = CarbonaraId, AddedOn = new DateTime(2026, 1, 15) });

            dbContext.SaveChanges();
            return dbContext;
        }
    }
}
