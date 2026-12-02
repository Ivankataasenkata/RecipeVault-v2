using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipeVault.Models;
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

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
