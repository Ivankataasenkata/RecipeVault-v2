using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipeVault.Services.Interfaces;

namespace RecipeVault.Controllers
{
    // Public ingredient directory with a name filter. Editing is an Admin-area task.
    [AllowAnonymous]
    public class IngredientController : Controller
    {
        private readonly IIngredientService ingredientService;

        public IngredientController(IIngredientService ingredientService)
        {
            this.ingredientService = ingredientService;
        }

        // GET: /Ingredient?searchTerm=gar
        public async Task<IActionResult> Index(string? searchTerm)
        {
            var model = await ingredientService.AllAsync(searchTerm);
            return View(model);
        }
    }
}
