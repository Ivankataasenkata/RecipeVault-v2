using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RecipeVault.Models;

using static RecipeVault.Common.ValidationConstants;

namespace RecipeVault.Data.Seed
{
    // Runtime seeding of everything that cannot live in HasData():
    // Identity roles and users (password hashes), extra recipes with reviews and
    // favourites from the seed accounts, plus linking the migration-seeded recipes
    // to the administrator account. Idempotent: safe to run on every start-up.
    public static class DbSeeder
    {
        public const string AdminEmail = "admin@recipevault.com";
        public const string AdminPassword = "Admin123!";
        public const string UserEmail = "user@recipevault.com";
        public const string UserPassword = "User123!";

        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var dbContext = serviceProvider.GetRequiredService<ApplicationDbContext>();

            await SeedRolesAsync(roleManager);

            var admin = await EnsureUserAsync(userManager, AdminEmail, AdminPassword, "RecipeVault Admin", AdministratorRoleName);
            var user = await EnsureUserAsync(userManager, UserEmail, UserPassword, "Demo User", UserRoleName);

            await AssignOrphanRecipesAsync(dbContext, admin);
            await SeedExtraRecipesAsync(dbContext, admin, user);
        }

        private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            foreach (var roleName in new[] { AdministratorRoleName, UserRoleName })
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }
        }

        private static async Task<ApplicationUser> EnsureUserAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            string password,
            string displayName,
            string roleName)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    DisplayName = displayName
                };

                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Could not create seed user '{email}': {errors}");
                }
            }

            if (!await userManager.IsInRoleAsync(user, roleName))
            {
                await userManager.AddToRoleAsync(user, roleName);
            }

            return user;
        }

        // Recipes inserted through HasData() have no author; make the administrator own them.
        private static async Task AssignOrphanRecipesAsync(ApplicationDbContext dbContext, ApplicationUser admin)
        {
            var orphanRecipes = await dbContext.Recipes
                .Where(r => r.AuthorId == null)
                .ToListAsync();

            if (orphanRecipes.Count == 0)
            {
                return;
            }

            foreach (var recipe in orphanRecipes)
            {
                recipe.AuthorId = admin.Id;
            }

            await dbContext.SaveChangesAsync();
        }

        // ----- extra sample content -----

        private sealed record IngredientLine(string Name, string Quantity);

        private sealed record ReviewSeed(ApplicationUser Author, int Rating, string? Comment);

        private sealed record RecipeSeed(
            string Title,
            string Cuisine,
            Difficulty Difficulty,
            int PrepTimeMinutes,
            int Servings,
            string Description,
            string Instructions,
            string ImageUrl,
            ApplicationUser Author,
            IngredientLine[] Ingredients,
            ReviewSeed[] Reviews,
            ApplicationUser[] FavoritedBy);

        // Six more recipes with photos, written by both seed accounts, each reviewed and some
        // bookmarked, so a fresh database already shows ratings, ownership and favourites.
        // A recipe is added only when no recipe with the same title exists.
        private static async Task SeedExtraRecipesAsync(ApplicationDbContext dbContext, ApplicationUser admin, ApplicationUser user)
        {
            await EnsureCuisineAsync(dbContext, "French", "Butter, wine and patience: the classics of French home cooking.");
            await EnsureCuisineAsync(dbContext, "Mexican", "Fresh, bold and colourful: lime, chilli, corn and avocado.");

            var recipes = new[]
            {
                new RecipeSeed(
                    "Bœuf Bourguignon", "French", Difficulty.Hard, 240, 6,
                    "Beef slowly braised in red wine with pearl onions, mushrooms and bacon. The Sunday dish of Burgundy.",
                    "Cut the beef into large cubes and pat dry.\nFry the bacon, then brown the beef in batches in the fat.\nSoften the onion and carrot, add the garlic and flour, then pour in the wine.\nReturn the meat, cover and braise in a low oven for three hours.\nFry the mushrooms separately and fold them in for the last 20 minutes.\nServe with mashed potatoes or crusty bread.",
                    "https://commons.wikimedia.org/wiki/Special:FilePath/Beef_bourguignon-01.jpg?width=800",
                    admin,
                    new[] { new IngredientLine("Beef", "1 kg"), new IngredientLine("Red wine", "750 ml"), new IngredientLine("Bacon", "150 g"), new IngredientLine("Carrot", "2"), new IngredientLine("Onion", "1 large"), new IngredientLine("Mushrooms", "250 g"), new IngredientLine("Garlic", "2 cloves") },
                    new[] { new ReviewSeed(user, 5, "Took the whole afternoon and was worth every minute."), new ReviewSeed(admin, 4, null) },
                    new[] { admin }),

                new RecipeSeed(
                    "Guacamole", "Mexican", Difficulty.Easy, 10, 4,
                    "Ripe avocados mashed with lime, onion and coriander. Ten minutes from bowl to table.",
                    "Halve the avocados, remove the stones and scoop into a bowl.\nMash roughly with a fork, keeping some texture.\nStir in finely chopped onion, crushed garlic and lime juice.\nSeason with salt and serve straight away with tortilla chips.",
                    "https://commons.wikimedia.org/wiki/Special:FilePath/Guacamole_IMGP1303.jpg?width=800",
                    user,
                    new[] { new IngredientLine("Avocado", "3 ripe"), new IngredientLine("Lime", "1"), new IngredientLine("Onion", "1/2"), new IngredientLine("Garlic", "1 clove") },
                    new[] { new ReviewSeed(admin, 5, "Simple and perfect. Do not skip the lime."), new ReviewSeed(user, 4, "I add a chopped tomato too.") },
                    new[] { user, admin }),

                new RecipeSeed(
                    "Chicken Tacos", "Mexican", Difficulty.Medium, 35, 4,
                    "Spiced chicken strips in warm tortillas with onion, lime and whatever toppings you like.",
                    "Slice the chicken and toss with paprika, cumin, salt and a little oil.\nFry on high heat until golden and cooked through.\nWarm the tortillas in a dry pan.\nFill with chicken, chopped onion and a squeeze of lime. Add guacamole if you have it.",
                    "https://commons.wikimedia.org/wiki/Special:FilePath/Chicken_Club_Tacos,_Chilis_(8428054670).jpg?width=800",
                    user,
                    new[] { new IngredientLine("Chicken", "500 g"), new IngredientLine("Tortilla", "8"), new IngredientLine("Onion", "1"), new IngredientLine("Lime", "1") },
                    new[] { new ReviewSeed(admin, 4, "Weeknight favourite in our house.") },
                    Array.Empty<ApplicationUser>()),

                new RecipeSeed(
                    "Crêpes", "French", Difficulty.Easy, 20, 4,
                    "Thin French pancakes. Fill them with sugar and lemon, jam, or ham and cheese for a savoury version.",
                    "Whisk the flour with the eggs, then gradually add the milk until smooth.\nStir in the melted butter and rest the batter for 15 minutes.\nHeat a lightly buttered pan, pour in a thin layer and swirl.\nCook for a minute, flip, and cook the other side briefly. Repeat.",
                    "https://commons.wikimedia.org/wiki/Special:FilePath/Crepes_dsc07085.jpg?width=800",
                    admin,
                    new[] { new IngredientLine("Flour", "250 g"), new IngredientLine("Eggs", "3"), new IngredientLine("Milk", "500 ml"), new IngredientLine("Butter", "50 g") },
                    new[] { new ReviewSeed(user, 5, "The kids ask for these every Sunday.") },
                    new[] { user }),

                new RecipeSeed(
                    "Banitsa", "Bulgarian", Difficulty.Medium, 60, 8,
                    "Golden, flaky filo pastry rolled around a filling of eggs, yogurt and crumbled white cheese.",
                    "Whisk the eggs with the yogurt and crumble in the cheese.\nLay out a sheet of filo, brush with butter and spread a line of filling along one edge.\nRoll into a rope and coil it into a buttered round tin. Repeat with the remaining sheets.\nBrush with butter and bake at 180°C for about 40 minutes until golden.\nRest for ten minutes before cutting.",
                    "https://commons.wikimedia.org/wiki/Special:FilePath/Traditional_homemade_Bulgarian_pastry_banitsa.jpg?width=800",
                    user,
                    new[] { new IngredientLine("Filo pastry", "500 g"), new IngredientLine("Feta cheese", "400 g"), new IngredientLine("Eggs", "4"), new IngredientLine("Yogurt", "200 g"), new IngredientLine("Butter", "100 g") },
                    new[] { new ReviewSeed(admin, 5, "Just like my grandmother's."), new ReviewSeed(user, 4, null) },
                    new[] { admin }),

                new RecipeSeed(
                    "Bibimbap", "Asian", Difficulty.Medium, 45, 2,
                    "A Korean rice bowl topped with seasoned vegetables, beef, a fried egg and gochujang, mixed together at the table.",
                    "Cook the rice.\nPrepare each vegetable separately so the colours stay distinct: blanch the spinach, sauté the carrot and mushrooms.\nSear the marinated beef on high heat.\nFry the eggs sunny-side up.\nArrange everything over the rice, add a spoon of gochujang and mix just before eating.",
                    "https://commons.wikimedia.org/wiki/Special:FilePath/Korean.food-Bibimbap-02.jpg?width=800",
                    admin,
                    new[] { new IngredientLine("Rice", "300 g"), new IngredientLine("Beef", "200 g"), new IngredientLine("Eggs", "2"), new IngredientLine("Carrot", "1"), new IngredientLine("Mushrooms", "100 g"), new IngredientLine("Gochujang", "2 tbsp") },
                    new[] { new ReviewSeed(user, 5, "So colourful. The gochujang makes it.") },
                    new[] { user })
            };

            var createdOn = new DateTime(2026, 11, 20);
            foreach (var seed in recipes)
            {
                // Trim() handles titles that were typed with stray spaces.
                bool exists = await dbContext.Recipes.AnyAsync(r => r.Title.Trim() == seed.Title);
                if (exists)
                {
                    continue;
                }

                var cuisine = await EnsureCuisineAsync(dbContext, seed.Cuisine, null);
                var recipe = new Recipe
                {
                    Title = seed.Title,
                    Description = seed.Description,
                    Instructions = seed.Instructions,
                    PrepTimeMinutes = seed.PrepTimeMinutes,
                    Servings = seed.Servings,
                    Difficulty = seed.Difficulty,
                    ImageUrl = seed.ImageUrl,
                    CuisineId = cuisine.Id,
                    AuthorId = seed.Author.Id,
                    CreatedOn = createdOn
                };
                createdOn = createdOn.AddDays(2);

                foreach (var line in seed.Ingredients)
                {
                    var ingredient = await EnsureIngredientAsync(dbContext, line.Name);
                    recipe.RecipeIngredients.Add(new RecipeIngredient { Ingredient = ingredient, Quantity = line.Quantity });
                }

                var reviewedOn = createdOn.AddDays(1);
                foreach (var review in seed.Reviews)
                {
                    recipe.Reviews.Add(new Review
                    {
                        UserId = review.Author.Id,
                        AuthorName = review.Author.DisplayName,
                        Rating = review.Rating,
                        Comment = review.Comment,
                        CreatedOn = reviewedOn
                    });
                    reviewedOn = reviewedOn.AddDays(1);
                }

                foreach (var fan in seed.FavoritedBy)
                {
                    recipe.Favorites.Add(new Favorite { UserId = fan.Id, AddedOn = reviewedOn });
                }

                dbContext.Recipes.Add(recipe);
                await dbContext.SaveChangesAsync();
            }
        }

        private static async Task<Cuisine> EnsureCuisineAsync(ApplicationDbContext dbContext, string name, string? description)
        {
            var cuisine = await dbContext.Cuisines.FirstOrDefaultAsync(c => c.Name == name);
            if (cuisine == null)
            {
                cuisine = new Cuisine { Name = name, Description = description };
                dbContext.Cuisines.Add(cuisine);
                await dbContext.SaveChangesAsync();
            }

            return cuisine;
        }

        private static async Task<Ingredient> EnsureIngredientAsync(ApplicationDbContext dbContext, string name)
        {
            string normalized = name.ToLower();
            var ingredient = await dbContext.Ingredients.FirstOrDefaultAsync(i => i.Name.ToLower() == normalized);
            if (ingredient == null)
            {
                ingredient = new Ingredient { Name = name };
                dbContext.Ingredients.Add(ingredient);
                await dbContext.SaveChangesAsync();
            }

            return ingredient;
        }
    }
}
