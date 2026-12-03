using Microsoft.EntityFrameworkCore;
using RecipeVault.Data;
using RecipeVault.Models;
using RecipeVault.Services.Interfaces;
using RecipeVault.ViewModels.Ingredient;

namespace RecipeVault.Services
{
    public class IngredientService : IIngredientService
    {
        private readonly ApplicationDbContext dbContext;

        public IngredientService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IngredientAllQueryModel> AllAsync(string? searchTerm)
        {
            IQueryable<Ingredient> query = dbContext.Ingredients.AsNoTracking();

            string? term = searchTerm?.Trim();
            if (!string.IsNullOrEmpty(term))
            {
                // Parameterised LIKE - the user's text never becomes part of the SQL itself.
                string pattern = $"%{term}%";
                query = query.Where(i => EF.Functions.Like(i.Name, pattern));
            }

            var ingredients = await query
                .OrderBy(i => i.Name)
                .Select(i => new IngredientAllViewModel
                {
                    Id = i.Id,
                    Name = i.Name,
                    RecipeCount = i.RecipeIngredients.Count()
                })
                .ToListAsync();

            return new IngredientAllQueryModel
            {
                SearchTerm = term,
                TotalIngredients = ingredients.Count,
                Ingredients = ingredients
            };
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await dbContext.Ingredients.AnyAsync(i => i.Id == id);
        }

        public async Task<bool> ExistsByNameAsync(string name)
        {
            string normalized = name.Trim().ToLower();
            return await dbContext.Ingredients.AnyAsync(i => i.Name.ToLower() == normalized);
        }

        public async Task<int> CreateAsync(IngredientFormViewModel model)
        {
            var ingredient = new Ingredient { Name = model.Name.Trim() };

            dbContext.Ingredients.Add(ingredient);
            await dbContext.SaveChangesAsync();
            return ingredient.Id;
        }

        public async Task<IngredientFormViewModel?> GetForEditAsync(int id)
        {
            return await dbContext.Ingredients
                .AsNoTracking()
                .Where(i => i.Id == id)
                .Select(i => new IngredientFormViewModel { Name = i.Name })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> EditAsync(int id, IngredientFormViewModel model)
        {
            var ingredient = await dbContext.Ingredients.FindAsync(id);
            if (ingredient == null)
            {
                return false;
            }

            ingredient.Name = model.Name.Trim();
            await dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var ingredient = await dbContext.Ingredients
                .Include(i => i.RecipeIngredients)
                .FirstOrDefaultAsync(i => i.Id == id);

            // An ingredient that recipes still use would leave them incomplete, so refuse.
            if (ingredient == null || ingredient.RecipeIngredients.Any())
            {
                return false;
            }

            dbContext.Ingredients.Remove(ingredient);
            await dbContext.SaveChangesAsync();
            return true;
        }
    }
}
