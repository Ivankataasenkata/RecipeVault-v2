using RecipeVault.ViewModels.Admin;

namespace RecipeVault.Services.Interfaces
{
    public interface IUserService
    {
        // All registered users with their role and activity counts.
        Task<IEnumerable<UserListViewModel>> AllAsync();

        // Grants the Administrator role; returns false when the user does not exist.
        Task<bool> MakeAdministratorAsync(string userId);

        // Revokes the Administrator role; returns false when the user does not exist.
        Task<bool> RemoveAdministratorAsync(string userId);
    }
}
