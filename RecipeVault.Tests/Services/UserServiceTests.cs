using Microsoft.AspNetCore.Identity;
using Moq;
using RecipeVault.Models;
using RecipeVault.Services;
using RecipeVault.Tests.Helpers;

using static RecipeVault.Common.ValidationConstants;

namespace RecipeVault.Tests.Services
{
    // UserManager is an Identity class with a lot of dependencies, so it is mocked;
    // the recipe/review counts still come from the in-memory database.
    public class UserServiceTests
    {
        private static Mock<UserManager<ApplicationUser>> MockUserManager()
        {
            var store = new Mock<IUserStore<ApplicationUser>>();
            return new Mock<UserManager<ApplicationUser>>(store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
        }

        [Fact]
        public async Task AllAsync_ListsUsersWithRoleAndActivityCounts()
        {
            using var dbContext = TestDbContextFactory.CreateSeeded();
            var admin = dbContext.Users.Single(u => u.Id == TestDbContextFactory.AdminId);
            var userManager = MockUserManager();
            userManager.Setup(m => m.GetUsersInRoleAsync(AdministratorRoleName))
                .ReturnsAsync(new List<ApplicationUser> { admin });
            var service = new UserService(dbContext, userManager.Object);

            var result = (await service.AllAsync()).ToList();

            Assert.Equal(2, result.Count);
            var adminRow = result.Single(u => u.Id == TestDbContextFactory.AdminId);
            var userRow = result.Single(u => u.Id == TestDbContextFactory.UserId);
            Assert.True(adminRow.IsAdministrator);
            Assert.False(userRow.IsAdministrator);
            Assert.Equal(2, adminRow.RecipeCount);
            Assert.Equal(1, adminRow.ReviewCount);
            Assert.Equal(1, userRow.RecipeCount);
            Assert.Equal(2, userRow.ReviewCount);
            Assert.Equal("Ivan", userRow.DisplayName);
        }

        [Fact]
        public async Task MakeAdministratorAsync_ExistingUserNotInRole_AddsRole()
        {
            using var dbContext = TestDbContextFactory.CreateEmpty();
            var user = new ApplicationUser { Id = "u1", DisplayName = "U" };
            var userManager = MockUserManager();
            userManager.Setup(m => m.FindByIdAsync("u1")).ReturnsAsync(user);
            userManager.Setup(m => m.IsInRoleAsync(user, AdministratorRoleName)).ReturnsAsync(false);
            userManager.Setup(m => m.AddToRoleAsync(user, AdministratorRoleName)).ReturnsAsync(IdentityResult.Success);
            var service = new UserService(dbContext, userManager.Object);

            Assert.True(await service.MakeAdministratorAsync("u1"));
            userManager.Verify(m => m.AddToRoleAsync(user, AdministratorRoleName), Times.Once);
        }

        [Fact]
        public async Task MakeAdministratorAsync_AlreadyAdmin_DoesNotAddTwice()
        {
            using var dbContext = TestDbContextFactory.CreateEmpty();
            var user = new ApplicationUser { Id = "u1", DisplayName = "U" };
            var userManager = MockUserManager();
            userManager.Setup(m => m.FindByIdAsync("u1")).ReturnsAsync(user);
            userManager.Setup(m => m.IsInRoleAsync(user, AdministratorRoleName)).ReturnsAsync(true);
            var service = new UserService(dbContext, userManager.Object);

            Assert.True(await service.MakeAdministratorAsync("u1"));
            userManager.Verify(m => m.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task MakeAdministratorAsync_MissingUser_ReturnsFalse()
        {
            using var dbContext = TestDbContextFactory.CreateEmpty();
            var userManager = MockUserManager();
            userManager.Setup(m => m.FindByIdAsync("nope")).ReturnsAsync((ApplicationUser?)null);
            var service = new UserService(dbContext, userManager.Object);

            Assert.False(await service.MakeAdministratorAsync("nope"));
        }

        [Fact]
        public async Task RemoveAdministratorAsync_AdminUser_RemovesRole()
        {
            using var dbContext = TestDbContextFactory.CreateEmpty();
            var user = new ApplicationUser { Id = "u1", DisplayName = "U" };
            var userManager = MockUserManager();
            userManager.Setup(m => m.FindByIdAsync("u1")).ReturnsAsync(user);
            userManager.Setup(m => m.IsInRoleAsync(user, AdministratorRoleName)).ReturnsAsync(true);
            userManager.Setup(m => m.RemoveFromRoleAsync(user, AdministratorRoleName)).ReturnsAsync(IdentityResult.Success);
            var service = new UserService(dbContext, userManager.Object);

            Assert.True(await service.RemoveAdministratorAsync("u1"));
            userManager.Verify(m => m.RemoveFromRoleAsync(user, AdministratorRoleName), Times.Once);
        }

        [Fact]
        public async Task RemoveAdministratorAsync_MissingUser_ReturnsFalse()
        {
            using var dbContext = TestDbContextFactory.CreateEmpty();
            var userManager = MockUserManager();
            userManager.Setup(m => m.FindByIdAsync("nope")).ReturnsAsync((ApplicationUser?)null);
            var service = new UserService(dbContext, userManager.Object);

            Assert.False(await service.RemoveAdministratorAsync("nope"));
        }
    }
}
