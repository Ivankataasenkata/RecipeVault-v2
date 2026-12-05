using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using static RecipeVault.Common.ValidationConstants;

namespace RecipeVault.Areas.Admin.Controllers
{
    // Every controller in the Admin area inherits this one, so the area name
    // and the Administrator-only rule are declared exactly once.
    [Area("Admin")]
    [Authorize(Roles = AdministratorRoleName)]
    public abstract class BaseAdminController : Controller
    {
    }
}
