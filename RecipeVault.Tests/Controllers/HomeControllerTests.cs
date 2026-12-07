using Microsoft.AspNetCore.Mvc;
using Moq;
using RecipeVault.Controllers;
using RecipeVault.Services.Interfaces;
using RecipeVault.Tests.Helpers;
using RecipeVault.ViewModels.Home;
using RecipeVault.ViewModels.Recipe;

namespace RecipeVault.Tests.Controllers
{
    public class HomeControllerTests
    {
        private readonly Mock<IRecipeService> recipeService = new();

        private HomeController CreateController()
        {
            var controller = new HomeController(recipeService.Object);
            ControllerTestHelper.Attach(controller, ControllerTestHelper.Anonymous());
            return controller;
        }

        [Fact]
        public async Task Index_ShowsSixLatestRecipes()
        {
            var latest = new List<RecipeAllViewModel>();
            recipeService.Setup(s => s.GetLatestAsync(6)).ReturnsAsync(latest);
            var controller = CreateController();

            var result = await controller.Index();

            Assert.Same(latest, Assert.IsType<ViewResult>(result).Model);
        }

        [Fact]
        public async Task Welcome_ReturnsWelcomeModel()
        {
            var model = new WelcomeViewModel();
            recipeService.Setup(s => s.GetWelcomeAsync(3, 3)).ReturnsAsync(model);
            var controller = CreateController();

            var result = await controller.Welcome();

            Assert.Same(model, Assert.IsType<ViewResult>(result).Model);
        }

        [Fact]
        public void Error_ReturnsServerErrorViewWith500()
        {
            var controller = CreateController();

            var result = controller.Error();

            Assert.Equal("ServerError", Assert.IsType<ViewResult>(result).ViewName);
            Assert.Equal(500, controller.Response.StatusCode);
        }

        [Fact]
        public void StatusCodeError_404_ReturnsNotFoundViewAndKeepsStatus()
        {
            var controller = CreateController();

            var result = controller.StatusCodeError(404);

            Assert.Equal("NotFound", Assert.IsType<ViewResult>(result).ViewName);
            Assert.Equal(404, controller.Response.StatusCode);
        }

        [Theory]
        [InlineData(403, 403)]
        [InlineData(400, 400)]
        [InlineData(0, 500)]     // nonsense code falls back to 500
        [InlineData(999, 500)]
        public void StatusCodeError_OtherCodes_ReturnServerErrorView(int code, int expectedStatus)
        {
            var controller = CreateController();

            var result = controller.StatusCodeError(code);

            Assert.Equal("ServerError", Assert.IsType<ViewResult>(result).ViewName);
            Assert.Equal(expectedStatus, controller.Response.StatusCode);
        }
    }
}
