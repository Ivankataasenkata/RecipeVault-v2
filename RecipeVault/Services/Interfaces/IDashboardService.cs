using RecipeVault.ViewModels.Admin;

namespace RecipeVault.Services.Interfaces
{
    public interface IDashboardService
    {
        // Row counts of the main tables for the Admin dashboard.
        Task<DashboardViewModel> GetStatsAsync();
    }
}
