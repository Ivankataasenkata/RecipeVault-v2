using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RecipeVault.Models;

namespace RecipeVault.Areas.Identity.Pages.Account
{
    // Custom logout page: signs the user out and always returns to the home page
    // instead of the default "You have successfully logged out" screen.
    [AllowAnonymous]
    public class LogoutModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly ILogger<LogoutModel> logger;

        public LogoutModel(SignInManager<ApplicationUser> signInManager, ILogger<LogoutModel> logger)
        {
            this.signInManager = signInManager;
            this.logger = logger;
        }

        // A direct GET (e.g. typed URL) just goes home; logging out requires a POST with anti-forgery token.
        public IActionResult OnGet()
        {
            return RedirectToAction("Welcome", "Home", new { area = "" });
        }

        public async Task<IActionResult> OnPost()
        {
            await signInManager.SignOutAsync();
            logger.LogInformation("User logged out.");

            TempData["Info"] = "You have been logged out. See you at the next meal!";
            return RedirectToAction("Welcome", "Home", new { area = "" });
        }
    }
}
