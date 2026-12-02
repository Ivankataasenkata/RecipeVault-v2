using System.Linq.Expressions;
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

        // Single projection used by every list-style query so the card data is always shaped the same way.
        private static readonly Expression<Func<Recipe, RecipeAllViewModel>> ToCard = r => new RecipeAllViewModel
        {
            Id = r.Id,
            Title = r.Title,
            ImageUrl = r.ImageUrl,
            PrepTimeMinutes = r.PrepTimeMinutes,
            Difficulty = r.Difficulty.ToString(),
            CuisineName = r.Cuisine.Name,
            AverageRating = r.Reviews.Any() ? r.Reviews.Average(rv => (double)rv.Rating) : 0,
            ReviewCount = r.Reviews.Count(),
            AuthorId = r.AuthorId
        };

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

        public async Task<RecipeAllQueryModel> GetAllAsync(string? searchTerm)
        {
            IQueryable<Recipe> query = dbContext.Recipes.AsNoTracking();

            string? term = searchTerm?.Trim();
            if (!string.IsNullOrEmpty(term))
            {
                // EF turns this into a parameterised LIKE, so user input never reaches SQL as text.
                string pattern = $"%{term}%";
                query = query.Where(r =>
                    EF.Functions.Like(r.Title, pattern) ||
                    EF.Functions.Like(r.Description, pattern) ||
                    EF.Functions.Like(r.Cuisine.Name, pattern));
            }

            var recipes = await query
                .OrderByDescending(r => r.CreatedOn)
                .Select(ToCard)
                .ToListAsync();

            return new RecipeAllQueryModel
            {
                SearchTerm = term,
                TotalRecipes = recipes.Count,
                Recipes = recipes
            };
        }

        public async Task<IEnumerable<RecipeAllViewModel>> GetLatestAsync(int count)
        {
            return await dbContext.Recipes
                .AsNoTracking()
                .OrderByDescending(r => r.CreatedOn)
                .Take(count)
                .Select(ToCard)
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
                .Select(ToCard)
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
                    Reviews = r.Reviews
                        .OrderByDescending(rv => rv.CreatedOn)
                        .Select(rv => new ReviewViewModel
                        {
                            AuthorName = rv.AuthorName,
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

        public async Task<bool> AddReviewAsync(ReviewFormViewModel model, string userId, string authorName)
        {
            bool recipeExists = await dbContext.Recipes.AnyAsync(r => r.Id == model.RecipeId);
            if (!recipeExists)
            {
                return false;
            }

            dbContext.Reviews.Add(new Review
            {
                RecipeId = model.RecipeId,
                UserId = userId,
                AuthorName = authorName,
                Rating = model.Rating,
                Comment = model.Comment,
                CreatedOn = DateTime.UtcNow
            });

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
