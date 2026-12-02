using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RecipeVault.Models;

using static RecipeVault.Common.ValidationConstants;

namespace RecipeVault.Data.Seed
{
    // Runtime seeding of everything that cannot live in HasData():
    // Identity roles and users (password hashes), plus linking the seeded
    // recipes to the administrator account. Safe to run on every start-up.
    public static class DbSeeder
    {
        public const string AdminEmail = "admin@recipevault.com";
        public const string AdminPassword = "Admin123!";
        public const string UserEmail = "user@recipevault.com";
        public const string UserPassword = "User123!";

        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var dbContext = serviceProvider.GetRequiredService<ApplicationDbContext>();

            await SeedRolesAsync(roleManager);

            var admin = await EnsureUserAsync(userManager, AdminEmail, AdminPassword, "RecipeVault Admin", AdministratorRoleName);
            await EnsureUserAsync(userManager, UserEmail, UserPassword, "Demo User", UserRoleName);

            await AssignOrphanRecipesAsync(dbContext, admin);
        }

        private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            foreach (var roleName in new[] { AdministratorRoleName, UserRoleName })
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }
        }

        private static async Task<ApplicationUser> EnsureUserAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            string password,
            string displayName,
            string roleName)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    DisplayName = displayName
                };

                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Could not create seed user '{email}': {errors}");
                }
            }

            if (!await userManager.IsInRoleAsync(user, roleName))
            {
                await userManager.AddToRoleAsync(user, roleName);
            }

            return user;
        }

        // Recipes inserted through HasData() have no author; make the administrator own them.
        private static async Task AssignOrphanRecipesAsync(ApplicationDbContext dbContext, ApplicationUser admin)
        {
            var orphanRecipes = await dbContext.Recipes
                .Where(r => r.AuthorId == null)
                .ToListAsync();

            if (orphanRecipes.Count == 0)
            {
                return;
            }

            foreach (var recipe in orphanRecipes)
            {
                recipe.AuthorId = admin.Id;
            }

            await dbContext.SaveChangesAsync();
        }
    }
}
