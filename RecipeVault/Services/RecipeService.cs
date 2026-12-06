using Microsoft.EntityFrameworkCore;
using RecipeVault.Data;
using RecipeVault.Models;
using RecipeVault.Services.Interfaces;
using RecipeVault.ViewModels.Home;
using RecipeVault.ViewModels.Recipe;

namespace RecipeVault.Services
{
    public class RecipeService : IRecipeService
    {
        private readonly ApplicationDbContext dbContext;

        public RecipeService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<WelcomeViewModel> GetWelcomeAsync(int topRatedCount, int reviewCount)
        {
            return new WelcomeViewModel
            {
                RecipeCount = await dbContext.Recipes.CountAsync(),
                CuisineCount = await dbContext.Cuisines.CountAsync(),
                ReviewCount = await dbContext.Reviews.CountAsync(),
                CookCount = await dbContext.Users.CountAsync(),
                Cuisines = await dbContext.Cuisines
                    .AsNoTracking()
                    .OrderBy(c => c.Name)
                    .Select(c => c.Name)
                    .ToListAsync(),
                TopRatedRecipes = await GetTopRatedAsync(topRatedCount),
                LatestReviews = await dbContext.Reviews
                    .AsNoTracking()
                    .Where(rv => rv.Comment != null && rv.Comment != "")
                    .OrderByDescending(rv => rv.CreatedOn)
                    .Take(reviewCount)
                    .Select(rv => new ReviewTeaserViewModel
                    {
                        RecipeId = rv.RecipeId,
                        RecipeTitle = rv.Recipe.Title,
                        AuthorName = rv.AuthorName,
                        Rating = rv.Rating,
                        Comment = rv.Comment,
                        CreatedOn = rv.CreatedOn
                    })
                    .ToListAsync()
            };
        }

        public async Task<RecipeAllQueryModel> GetAllAsync(RecipeAllQueryModel query)
        {
            IQueryable<Recipe> recipes = dbContext.Recipes.AsNoTracking();

            string? term = query.SearchTerm?.Trim();
            if (!string.IsNullOrEmpty(term))
            {
                // EF turns this into a parameterised LIKE, so user input never reaches SQL as text.
                string pattern = $"%{term}%";
                recipes = recipes.Where(r =>
                    EF.Functions.Like(r.Title, pattern) ||
                    EF.Functions.Like(r.Description, pattern) ||
                    EF.Functions.Like(r.Cuisine.Name, pattern) ||
                    r.RecipeIngredients.Any(ri => EF.Functions.Like(ri.Ingredient.Name, pattern)));
            }

            if (query.CuisineId.HasValue)
            {
                recipes = recipes.Where(r => r.CuisineId == query.CuisineId.Value);
            }

            if (query.Difficulty.HasValue)
            {
                recipes = recipes.Where(r => r.Difficulty == query.Difficulty.Value);
            }

            recipes = query.Sorting switch
            {
                RecipeSorting.Oldest => recipes.OrderBy(r => r.CreatedOn),
                RecipeSorting.TitleAsc => recipes.OrderBy(r => r.Title),
                RecipeSorting.Quickest => recipes.OrderBy(r => r.PrepTimeMinutes).ThenBy(r => r.Title),
                RecipeSorting.HighestRated => recipes
                    .OrderByDescending(r => r.Reviews.Any() ? r.Reviews.Average(rv => (double)rv.Rating) : 0)
                    .ThenByDescending(r => r.Reviews.Count())
                    .ThenByDescending(r => r.CreatedOn),
                _ => recipes.OrderByDescending(r => r.CreatedOn)
            };

            int total = await recipes.CountAsync();

            // Keep the page inside 1..TotalPages so a stale or hand-edited URL still shows recipes.
            int lastPage = Math.Max(1, (int)Math.Ceiling(total / (double)RecipeAllQueryModel.RecipesPerPage));
            int page = Math.Clamp(query.CurrentPage, 1, lastPage);

            query.SearchTerm = term;
            query.CurrentPage = page;
            query.TotalRecipes = total;
            query.Recipes = await recipes
                .Skip((page - 1) * RecipeAllQueryModel.RecipesPerPage)
                .Take(RecipeAllQueryModel.RecipesPerPage)
                .Select(RecipeProjections.ToCard)
                .ToListAsync();
            query.Cuisines = await GetCuisinesAsync();

            return query;
        }

        public async Task<IEnumerable<RecipeAllViewModel>> GetLatestAsync(int count)
        {
            return await dbContext.Recipes
                .AsNoTracking()
                .OrderByDescending(r => r.CreatedOn)
                .Take(count)
                .Select(RecipeProjections.ToCard)
                .ToListAsync();
        }

        public async Task<IEnumerable<RecipeAllViewModel>> GetTopRatedAsync(int count)
        {
            // Reviewed recipes first (by average, then by number of reviews), newest as a tiebreaker.
            return await dbContext.Recipes
                .AsNoTracking()
                .OrderByDescending(r => r.Reviews.Any() ? r.Reviews.Average(rv => (double)rv.Rating) : 0)
                .ThenByDescending(r => r.Reviews.Count())
                .ThenByDescending(r => r.CreatedOn)
                .Take(count)
                .Select(RecipeProjections.ToCard)
                .ToListAsync();
        }

        public async Task<RecipeDetailsViewModel?> GetDetailsAsync(int id)
        {
            return await dbContext.Recipes
                .AsNoTracking()
                .Where(r => r.Id == id)
                .Select(r => new RecipeDetailsViewModel
                {
                    Id = r.Id,
                    Title = r.Title,
                    Description = r.Description,
                    Instructions = r.Instructions,
                    PrepTimeMinutes = r.PrepTimeMinutes,
                    Servings = r.Servings,
                    Difficulty = r.Difficulty.ToString(),
                    ImageUrl = r.ImageUrl,
                    CreatedOn = r.CreatedOn,
                    CuisineName = r.Cuisine.Name,
                    AuthorId = r.AuthorId,
                    AuthorName = r.Author != null ? r.Author.DisplayName : "RecipeVault",
                    Ingredients = r.RecipeIngredients
                        .Select(ri => ri.Quantity + " " + ri.Ingredient.Name)
                        .ToList(),
                    AverageRating = r.Reviews.Any() ? r.Reviews.Average(rv => (double)rv.Rating) : 0,
                    FavoriteCount = r.Favorites.Count(),
                    Reviews = r.Reviews
                        .OrderByDescending(rv => rv.CreatedOn)
                        .Select(rv => new ReviewViewModel
                        {
                            Id = rv.Id,
                            AuthorName = rv.AuthorName,
                            UserId = rv.UserId,
                            Rating = rv.Rating,
                            Comment = rv.Comment,
                            CreatedOn = rv.CreatedOn
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<RecipeFormViewModel> GetEmptyFormAsync()
        {
            return new RecipeFormViewModel
            {
                Cuisines = await GetCuisinesAsync()
            };
        }

        public async Task<RecipeFormViewModel?> GetForEditAsync(int id)
        {
            var model = await dbContext.Recipes
                .AsNoTracking()
                .Where(r => r.Id == id)
                .Select(r => new RecipeFormViewModel
                {
                    Title = r.Title,
                    Description = r.Description,
                    Instructions = r.Instructions,
                    PrepTimeMinutes = r.PrepTimeMinutes,
                    Servings = r.Servings,
                    Difficulty = r.Difficulty,
                    ImageUrl = r.ImageUrl,
                    CuisineId = r.CuisineId
                })
                .FirstOrDefaultAsync();

            if (model != null)
            {
                model.Cuisines = await GetCuisinesAsync();
            }

            return model;
        }

        public async Task<string?> GetAuthorIdAsync(int id)
        {
            return await dbContext.Recipes
                .AsNoTracking()
                .Where(r => r.Id == id)
                .Select(r => r.AuthorId)
                .FirstOrDefaultAsync();
        }

        public async Task<int> CreateAsync(RecipeFormViewModel model, string authorId)
        {
            var recipe = new Recipe
            {
                Title = model.Title,
                Description = model.Description,
                Instructions = model.Instructions,
                PrepTimeMinutes = model.PrepTimeMinutes,
                Servings = model.Servings,
                Difficulty = model.Difficulty,
                ImageUrl = model.ImageUrl,
                CuisineId = model.CuisineId,
                AuthorId = authorId,
                CreatedOn = DateTime.UtcNow
            };

            dbContext.Recipes.Add(recipe);
            await dbContext.SaveChangesAsync();
            return recipe.Id;
        }

        public async Task<bool> EditAsync(int id, RecipeFormViewModel model)
        {
            var recipe = await dbContext.Recipes.FindAsync(id);
            if (recipe == null)
            {
                return false;
            }

            recipe.Title = model.Title;
            recipe.Description = model.Description;
            recipe.Instructions = model.Instructions;
            recipe.PrepTimeMinutes = model.PrepTimeMinutes;
            recipe.Servings = model.Servings;
            recipe.Difficulty = model.Difficulty;
            recipe.ImageUrl = model.ImageUrl;
            recipe.CuisineId = model.CuisineId;

            await dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var recipe = await dbContext.Recipes.FindAsync(id);
            if (recipe == null)
            {
                return false;
            }

            dbContext.Recipes.Remove(recipe);
            await dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<ICollection<CuisineDropdownViewModel>> GetCuisinesAsync()
        {
            return await dbContext.Cuisines
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new CuisineDropdownViewModel { Id = c.Id, Name = c.Name })
                .ToListAsync();
        }
    }
}
