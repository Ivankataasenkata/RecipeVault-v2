using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moq;
using RecipeVault.Areas.Admin.Controllers;
using RecipeVault.Services.Interfaces;
using RecipeVault.Tests.Helpers;
using RecipeVault.ViewModels.Admin;
using RecipeVault.ViewModels.Cuisine;
using RecipeVault.ViewModels.Ingredient;

using static RecipeVault.Common.ValidationConstants;

namespace RecipeVault.Tests.Controllers
{
    // The Admin area controllers are thin wrappers over the services, so these tests focus on
    // the decisions they make themselves: validation, refusals, flash messages and redirects.
    public class AdminControllerTests
    {
        private const string AdminId = "admin-1";

        [Fact]
        public void BaseAdminController_RequiresTheAdministratorRoleForTheWholeArea()
        {
            var type = typeof(BaseAdminController);

            var area = Assert.Single(type.GetCustomAttributes(typeof(AreaAttribute), false).Cast<AreaAttribute>());
            var authorize = Assert.Single(type.GetCustomAttributes(typeof(AuthorizeAttribute), false).Cast<AuthorizeAttribute>());
            Assert.Equal("Admin", area.RouteValue);
            Assert.Equal(AdministratorRoleName, authorize.Roles);
            Assert.True(typeof(DashboardController).IsSubclassOf(type));
            Assert.True(typeof(CuisineController).IsSubclassOf(type));
            Assert.True(typeof(IngredientController).IsSubclassOf(type));
            Assert.True(typeof(UserController).IsSubclassOf(type));
        }

        // ---------- Dashboard ----------

        [Fact]
        public async Task Dashboard_Index_ReturnsStatsFromService()
        {
            var stats = new DashboardViewModel { RecipeCount = 5 };
            var service = new Mock<IDashboardService>();
            service.Setup(s => s.GetStatsAsync()).ReturnsAsync(stats);
            var controller = new DashboardController(service.Object);

            var result = await controller.Index();

            Assert.Same(stats, Assert.IsType<ViewResult>(result).Model);
        }

        // ---------- Cuisine ----------

        [Fact]
        public async Task Cuisine_CreatePost_InvalidModel_ReturnsViewWithoutSaving()
        {
            var service = new Mock<ICuisineService>();
            var controller = new CuisineController(service.Object);
            ControllerTestHelper.Attach(controller, ControllerTestHelper.SignedIn(AdminId, true));
            controller.ModelState.AddModelError("Name", "Required");

            var result = await controller.Create(new CuisineFormViewModel());

            Assert.IsType<ViewResult>(result);
            service.Verify(s => s.CreateAsync(It.IsAny<CuisineFormViewModel>()), Times.Never);
        }

        [Fact]
        public async Task Cuisine_CreatePost_Valid_SavesSetsFlashAndRedirectsToIndex()
        {
            var service = new Mock<ICuisineService>();
            service.Setup(s => s.CreateAsync(It.IsAny<CuisineFormViewModel>())).ReturnsAsync(7);
            var controller = new CuisineController(service.Object);
            ControllerTestHelper.Attach(controller, ControllerTestHelper.SignedIn(AdminId, true));

            var result = await controller.Create(new CuisineFormViewModel { Name = "French" });

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirect.ActionName);
            Assert.Contains("French", (string)controller.TempData["Success"]!);
        }

        [Fact]
        public async Task Cuisine_EditGet_Unknown_ReturnsNotFound()
        {
            var service = new Mock<ICuisineService>();
            service.Setup(s => s.GetForEditAsync(9999)).ReturnsAsync((CuisineFormViewModel?)null);
            var controller = new CuisineController(service.Object);

            Assert.IsType<NotFoundResult>(await controller.Edit(9999));
        }

        [Fact]
        public async Task Cuisine_DeleteConfirmed_InUse_SetsErrorFlashAndRedirects()
        {
            var service = new Mock<ICuisineService>();
            service.Setup(s => s.ExistsAsync(1)).ReturnsAsync(true);
            service.Setup(s => s.DeleteAsync(1)).ReturnsAsync(false);
            var controller = new CuisineController(service.Object);
            ControllerTestHelper.Attach(controller, ControllerTestHelper.SignedIn(AdminId, true));

            var result = await controller.DeleteConfirmed(1);

            Assert.IsType<RedirectToActionResult>(result);
            Assert.NotNull(controller.TempData["Error"]);
            Assert.Null(controller.TempData["Success"]);
        }

        [Fact]
        public async Task Cuisine_DeleteConfirmed_Unknown_ReturnsNotFound()
        {
            var service = new Mock<ICuisineService>();
            service.Setup(s => s.ExistsAsync(9999)).ReturnsAsync(false);
            var controller = new CuisineController(service.Object);

            Assert.IsType<NotFoundResult>(await controller.DeleteConfirmed(9999));
            service.Verify(s => s.DeleteAsync(It.IsAny<int>()), Times.Never);
        }

        // ---------- Ingredient ----------

        [Fact]
        public async Task Ingredient_CreatePost_DuplicateName_IsRejectedWithModelError()
        {
            var service = new Mock<IIngredientService>();
            service.Setup(s => s.ExistsByNameAsync("Eggs")).ReturnsAsync(true);
            var controller = new IngredientController(service.Object);
            ControllerTestHelper.Attach(controller, ControllerTestHelper.SignedIn(AdminId, true));

            var result = await controller.Create(new IngredientFormViewModel { Name = "Eggs" });

            Assert.IsType<ViewResult>(result);
            Assert.False(controller.ModelState.IsValid);
            Assert.True(controller.ModelState.ContainsKey("Name"));
            service.Verify(s => s.CreateAsync(It.IsAny<IngredientFormViewModel>()), Times.Never);
        }

        [Fact]
        public async Task Ingredient_CreatePost_NewName_SavesAndRedirects()
        {
            var service = new Mock<IIngredientService>();
            service.Setup(s => s.ExistsByNameAsync("Basil")).ReturnsAsync(false);
            service.Setup(s => s.CreateAsync(It.IsAny<IngredientFormViewModel>())).ReturnsAsync(9);
            var controller = new IngredientController(service.Object);
            ControllerTestHelper.Attach(controller, ControllerTestHelper.SignedIn(AdminId, true));

            var result = await controller.Create(new IngredientFormViewModel { Name = "Basil" });

            Assert.Equal("Index", Assert.IsType<RedirectToActionResult>(result).ActionName);
            service.Verify(s => s.CreateAsync(It.IsAny<IngredientFormViewModel>()), Times.Once);
        }

        [Fact]
        public async Task Ingredient_DeleteConfirmed_InUse_SetsErrorFlash()
        {
            var service = new Mock<IIngredientService>();
            service.Setup(s => s.ExistsAsync(1)).ReturnsAsync(true);
            service.Setup(s => s.DeleteAsync(1)).ReturnsAsync(false);
            var controller = new IngredientController(service.Object);
            ControllerTestHelper.Attach(controller, ControllerTestHelper.SignedIn(AdminId, true));

            await controller.DeleteConfirmed(1);

            Assert.NotNull(controller.TempData["Error"]);
        }

        // ---------- User ----------

        [Fact]
        public async Task User_Index_ListsUsers()
        {
            var users = new List<UserListViewModel> { new UserListViewModel { Id = "u", Email = "u@x", DisplayName = "U" } };
            var service = new Mock<IUserService>();
            service.Setup(s => s.AllAsync()).ReturnsAsync(users);
            var controller = new UserController(service.Object);

            var result = await controller.Index();

            Assert.Same(users, Assert.IsType<ViewResult>(result).Model);
        }

        [Fact]
        public async Task User_RemoveAdmin_OnYourself_IsRefused()
        {
            var service = new Mock<IUserService>();
            var controller = new UserController(service.Object);
            ControllerTestHelper.Attach(controller, ControllerTestHelper.SignedIn(AdminId, true));

            var result = await controller.RemoveAdmin(AdminId);

            Assert.IsType<RedirectToActionResult>(result);
            Assert.NotNull(controller.TempData["Error"]);
            service.Verify(s => s.RemoveAdministratorAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task User_RemoveAdmin_OnSomeoneElse_RemovesTheRole()
        {
            var service = new Mock<IUserService>();
            service.Setup(s => s.RemoveAdministratorAsync("other")).ReturnsAsync(true);
            var controller = new UserController(service.Object);
            ControllerTestHelper.Attach(controller, ControllerTestHelper.SignedIn(AdminId, true));

            var result = await controller.RemoveAdmin("other");

            Assert.IsType<RedirectToActionResult>(result);
            Assert.NotNull(controller.TempData["Info"]);
            service.Verify(s => s.RemoveAdministratorAsync("other"), Times.Once);
        }

        [Fact]
        public async Task User_MakeAdmin_UnknownUser_ReturnsNotFound()
        {
            var service = new Mock<IUserService>();
            service.Setup(s => s.MakeAdministratorAsync("nope")).ReturnsAsync(false);
            var controller = new UserController(service.Object);
            ControllerTestHelper.Attach(controller, ControllerTestHelper.SignedIn(AdminId, true));

            Assert.IsType<NotFoundResult>(await controller.MakeAdmin("nope"));
        }
    }
}
