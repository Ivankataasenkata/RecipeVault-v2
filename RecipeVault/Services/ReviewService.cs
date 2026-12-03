using Microsoft.EntityFrameworkCore;
using RecipeVault.Data;
using RecipeVault.Models;
using RecipeVault.Services.Interfaces;
using RecipeVault.ViewModels.Recipe;

namespace RecipeVault.Services
{
    public class ReviewService : IReviewService
    {
        private readonly ApplicationDbContext dbContext;

        public ReviewService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<ReviewViewModel>> ByRecipeAsync(int recipeId)
        {
            return await dbContext.Reviews
                .AsNoTracking()
                .Where(rv => rv.RecipeId == recipeId)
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
                .ToListAsync();
        }

        public async Task<bool> AddAsync(ReviewFormViewModel model, string userId, string authorName)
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
                Comment = string.IsNullOrWhiteSpace(model.Comment) ? null : model.Comment.Trim(),
                CreatedOn = DateTime.UtcNow
            });

            await dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<ReviewOwnershipViewModel?> GetOwnershipAsync(int reviewId)
        {
            return await dbContext.Reviews
                .AsNoTracking()
                .Where(rv => rv.Id == reviewId)
                .Select(rv => new ReviewOwnershipViewModel
                {
                    Id = rv.Id,
                    RecipeId = rv.RecipeId,
                    UserId = rv.UserId
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> DeleteAsync(int reviewId)
        {
            var review = await dbContext.Reviews.FindAsync(reviewId);
            if (review == null)
            {
                return false;
            }

            dbContext.Reviews.Remove(review);
            await dbContext.SaveChangesAsync();
            return true;
        }
    }
}
