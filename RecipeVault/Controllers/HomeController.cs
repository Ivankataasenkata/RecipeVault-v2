using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipeVault.Services.Interfaces;

namespace RecipeVault.Controllers;

public class HomeController : Controller
{
    private readonly IRecipeService recipeService;

    public HomeController(IRecipeService recipeService)
    {
        this.recipeService = recipeService;
    }

    public async Task<IActionResult> Index()
    {
        // Six latest recipes feed the interactive "menu du jour" board.
        var latestRecipes = await recipeService.GetLatestAsync(6);
        return View(latestRecipes);
    }

    // Public landing page: what RecipeVault is, live numbers and Login/Register calls to action.
    // Users land here after logging out.
    [AllowAnonymous]
    public async Task<IActionResult> Welcome()
    {
        var model = await recipeService.GetWelcomeAsync(topRatedCount: 3, reviewCount: 3);
        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    // Reached through UseExceptionHandler when an unhandled exception escapes an action.
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        Response.StatusCode = StatusCodes.Status500InternalServerError;
        return View("ServerError");
    }

    // Reached through UseStatusCodePagesWithReExecute for responses with no body
    // (NotFound() from a controller, an unknown URL, a 403 from a filter, ...).
    // The explicit route is needed because the default route would bind the segment as "id".
    [Route("Home/StatusCodeError/{code:int}")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult StatusCodeError(int code)
    {
        // Keep the original status code on the response (a styled 404 must still be a 404).
        Response.StatusCode = code is >= 400 and <= 599 ? code : StatusCodes.Status500InternalServerError;

        return code == StatusCodes.Status404NotFound
            ? View("NotFound")
            : View("ServerError");
    }
}
