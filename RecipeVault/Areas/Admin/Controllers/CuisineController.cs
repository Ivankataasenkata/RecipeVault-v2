using Microsoft.AspNetCore.Mvc;
using RecipeVault.Services.Interfaces;
using RecipeVault.ViewModels.Cuisine;

namespace RecipeVault.Areas.Admin.Controllers
{
    // Administrators manage the list of cuisines here. Public browsing stays in /Cuisine.
    public class CuisineController : BaseAdminController
    {
        private readonly ICuisineService cuisineService;

        public CuisineController(ICuisineService cuisineService)
        {
            this.cuisineService = cuisineService;
        }

        // GET: /Admin/Cuisine
        public async Task<IActionResult> Index()
        {
            var model = await cuisineService.AllAsync();
            return View(model);
        }

        // GET: /Admin/Cuisine/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new CuisineFormViewModel());
        }

        // POST: /Admin/Cuisine/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CuisineFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await cuisineService.CreateAsync(model);
            TempData["Success"] = $"Cuisine \"{model.Name}\" was added.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Cuisine/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await cuisineService.GetForEditAsync(id);
            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        // POST: /Admin/Cuisine/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CuisineFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool success = await cuisineService.EditAsync(id, model);
            if (!success)
            {
                return NotFound();
            }

            TempData["Success"] = $"Cuisine \"{model.Name}\" was updated.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Cuisine/Delete/5 - confirmation page
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var model = await cuisineService.DetailsAsync(id);
            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        // POST: /Admin/Cuisine/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!await cuisineService.ExistsAsync(id))
            {
                return NotFound();
            }

            bool success = await cuisineService.DeleteAsync(id);
            if (success)
            {
                TempData["Success"] = "The cuisine was deleted.";
            }
            else
            {
                TempData["Error"] = "This cuisine still has recipes. Move or delete them first.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
