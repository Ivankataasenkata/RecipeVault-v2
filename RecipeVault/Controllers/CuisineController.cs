using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipeVault.Services.Interfaces;

namespace RecipeVault.Controllers
{
    // Public browsing of cuisines. Managing them (create/edit/delete) lives in the Admin area.
    [AllowAnonymous]
    public class CuisineController : Controller
    {
        private readonly ICuisineService cuisineService;

        public CuisineController(ICuisineService cuisineService)
        {
            this.cuisineService = cuisineService;
        }

        // GET: /Cuisine
        public async Task<IActionResult> Index()
        {
            var model = await cuisineService.AllAsync();
            return View(model);
        }

        // GET: /Cuisine/Details/1
        public async Task<IActionResult> Details(int id)
        {
            var model = await cuisineService.DetailsAsync(id);
            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }
    }
}
