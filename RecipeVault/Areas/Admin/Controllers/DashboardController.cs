using Microsoft.AspNetCore.Mvc;
using RecipeVault.Services.Interfaces;

namespace RecipeVault.Areas.Admin.Controllers
{
    // GET: /Admin or /Admin/Dashboard - entry point of the administration area.
    public class DashboardController : BaseAdminController
    {
        private readonly IDashboardService dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            this.dashboardService = dashboardService;
        }

        public async Task<IActionResult> Index()
        {
            var model = await dashboardService.GetStatsAsync();
            return View(model);
        }
    }
}
