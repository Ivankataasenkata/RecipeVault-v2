using Microsoft.AspNetCore.Mvc;
using RecipeVault.Services.Interfaces;
using RecipeVault.ViewModels.Ingredient;

namespace RecipeVault.Areas.Admin.Controllers
{
    // Administrators maintain the pantry here. Public browsing stays in /Ingredient.
    public class IngredientController : BaseAdminController
    {
        private readonly IIngredientService ingredientService;

        public IngredientController(IIngredientService ingredientService)
        {
            this.ingredientService = ingredientService;
        }

        // GET: /Admin/Ingredient?searchTerm=gar
        public async Task<IActionResult> Index(string? searchTerm)
        {
            var model = await ingredientService.AllAsync(searchTerm);
            return View(model);
        }

        // GET: /Admin/Ingredient/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new IngredientFormViewModel());
        }

        // POST: /Admin/Ingredient/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IngredientFormViewModel model)
        {
            if (ModelState.IsValid && await ingredientService.ExistsByNameAsync(model.Name))
            {
                ModelState.AddModelError(nameof(model.Name), "An ingredient with this name already exists.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await ingredientService.CreateAsync(model);
            TempData["Success"] = $"Ingredient \"{model.Name}\" was added.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Ingredient/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await ingredientService.GetForEditAsync(id);
            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        // POST: /Admin/Ingredient/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IngredientFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool success = await ingredientService.EditAsync(id, model);
            if (!success)
            {
                return NotFound();
            }

            TempData["Success"] = $"Ingredient \"{model.Name}\" was updated.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Ingredient/Delete/5 - confirmation page
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var model = await ingredientService.GetForEditAsync(id);
            if (model == null)
            {
                return NotFound();
            }

            ViewData["Id"] = id;
            return View(model);
        }

        // POST: /Admin/Ingredient/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!await ingredientService.ExistsAsync(id))
            {
                return NotFound();
            }

            bool success = await ingredientService.DeleteAsync(id);
            if (success)
            {
                TempData["Success"] = "The ingredient was deleted.";
            }
            else
            {
                TempData["Error"] = "This ingredient is used by recipes and cannot be deleted.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
