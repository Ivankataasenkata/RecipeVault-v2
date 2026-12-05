using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RecipeVault.Data;
using RecipeVault.Models;
using RecipeVault.Services.Interfaces;
using RecipeVault.ViewModels.Admin;

using static RecipeVault.Common.ValidationConstants;

namespace RecipeVault.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext dbContext;
        private readonly UserManager<ApplicationUser> userManager;

        public UserService(ApplicationDbContext dbContext, UserManager<ApplicationUser> userManager)
        {
            this.dbContext = dbContext;
            this.userManager = userManager;
        }

        public async Task<IEnumerable<UserListViewModel>> AllAsync()
        {
            var users = await dbContext.Users
                .AsNoTracking()
                .OrderBy(u => u.Email)
                .Select(u => new UserListViewModel
                {
                    Id = u.Id,
                    Email = u.Email!,
                    DisplayName = u.DisplayName,
                    RecipeCount = dbContext.Recipes.Count(r => r.AuthorId == u.Id),
                    ReviewCount = dbContext.Reviews.Count(rv => rv.UserId == u.Id)
                })
                .ToListAsync();

            // Role membership lives in a join table; one query gives every admin id.
            var adminIds = (await userManager.GetUsersInRoleAsync(AdministratorRoleName))
                .Select(u => u.Id)
                .ToHashSet();

            foreach (var user in users)
            {
                user.IsAdministrator = adminIds.Contains(user.Id);
            }

            return users;
        }

        public async Task<bool> MakeAdministratorAsync(string userId)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return false;
            }

            if (!await userManager.IsInRoleAsync(user, AdministratorRoleName))
            {
                await userManager.AddToRoleAsync(user, AdministratorRoleName);
            }

            return true;
        }

        public async Task<bool> RemoveAdministratorAsync(string userId)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return false;
            }

            if (await userManager.IsInRoleAsync(user, AdministratorRoleName))
            {
                await userManager.RemoveFromRoleAsync(user, AdministratorRoleName);
            }

            return true;
        }
    }
}
