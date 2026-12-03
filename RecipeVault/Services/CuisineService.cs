using Microsoft.EntityFrameworkCore;
using RecipeVault.Data;
using RecipeVault.Models;
using RecipeVault.Services.Interfaces;
using RecipeVault.ViewModels.Cuisine;
using RecipeVault.ViewModels.Recipe;

namespace RecipeVault.Services
{
    public class CuisineService : ICuisineService
    {
        private readonly ApplicationDbContext dbContext;

        public CuisineService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<CuisineAllViewModel>> AllAsync()
        {
            return await dbContext.Cuisines
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new CuisineAllViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    RecipeCount = c.Recipes.Count(),
                    CoverImageUrl = c.Recipes
                        .Where(r => r.ImageUrl != null)
                        .OrderByDescending(r => r.CreatedOn)
                        .Select(r => r.ImageUrl)
                        .FirstOrDefault()
                })
                .ToListAsync();
        }

        public async Task<CuisineDetailsViewModel?> DetailsAsync(int id)
        {
            var cuisine = await dbContext.Cuisines
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CuisineDetailsViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description
                })
                .FirstOrDefaultAsync();

            if (cuisine == null)
            {
                return null;
            }

            cuisine.Recipes = await dbContext.Recipes
                .AsNoTracking()
                .Where(r => r.CuisineId == id)
                .OrderByDescending(r => r.CreatedOn)
                .Select(RecipeProjections.ToCard)
                .ToListAsync();

            return cuisine;
        }

        public async Task<ICollection<CuisineDropdownViewModel>> DropdownAsync()
        {
            return await dbContext.Cuisines
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new CuisineDropdownViewModel { Id = c.Id, Name = c.Name })
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await dbContext.Cuisines.AnyAsync(c => c.Id == id);
        }

        public async Task<int> CreateAsync(CuisineFormViewModel model)
        {
            var cuisine = new Cuisine
            {
                Name = model.Name.Trim(),
                Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim()
            };

            dbContext.Cuisines.Add(cuisine);
            await dbContext.SaveChangesAsync();
            return cuisine.Id;
        }

        public async Task<CuisineFormViewModel?> GetForEditAsync(int id)
        {
            return await dbContext.Cuisines
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CuisineFormViewModel
                {
                    Name = c.Name,
                    Description = c.Description
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> EditAsync(int id, CuisineFormViewModel model)
        {
            var cuisine = await dbContext.Cuisines.FindAsync(id);
            if (cuisine == null)
            {
                return false;
            }

            cuisine.Name = model.Name.Trim();
            cuisine.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();

            await dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var cuisine = await dbContext.Cuisines
                .Include(c => c.Recipes)
                .FirstOrDefaultAsync(c => c.Id == id);

            // Recipes point at their cuisine, so a cuisine in use cannot simply disappear.
            if (cuisine == null || cuisine.Recipes.Any())
            {
                return false;
            }

            dbContext.Cuisines.Remove(cuisine);
            await dbContext.SaveChangesAsync();
            return true;
        }
    }
}
