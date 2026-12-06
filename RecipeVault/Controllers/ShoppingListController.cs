using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RecipeVault.Controllers
{
    // The shopping list lives entirely in the browser (HTML5 Local Storage):
    // this controller only serves the page; shopping-list.js reads and writes the data.
    [AllowAnonymous]
    public class ShoppingListController : Controller
    {
        // GET: /ShoppingList
        public IActionResult Index()
        {
            return View();
        }
    }
}
