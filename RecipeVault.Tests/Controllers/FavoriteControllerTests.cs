using Microsoft.AspNetCore.Mvc;
using Moq;
using RecipeVault.Controllers;
using RecipeVault.Services.Interfaces;
using RecipeVault.Tests.Helpers;
using RecipeVault.ViewModels.Favorite;

namespace RecipeVault.Tests.Controllers
{
    public class FavoriteControllerTests
    {
        private const string UserId = "user-1";
        private readonly Mock<IFavoriteService> favoriteService = new();

        private FavoriteController CreateController(bool ajax)
        {
            var controller = new FavoriteController(favoriteService.Object);
            ControllerTestHelper.Attach(controller, ControllerTestHelper.SignedIn(UserId), ajax);
            return controller;
        }

        private static object? Property(object value, string name) =>
            value.GetType().GetProperty(name)!.GetValue(value);

        [Fact]
        public async Task Mine_ReturnsViewWithTheUsersFavorites()
        {
            var list = new FavoriteListViewModel { TotalCount = 1 };
            favoriteService.Setup(f => f.MineAsync(UserId)).ReturnsAsync(list);
            var controller = CreateController(ajax: false);

            var result = await controller.Mine();

            Assert.Same(list, Assert.IsType<ViewResult>(result).Model);
        }

        [Fact]
        public async Task Toggle_Ajax_ReturnsJsonWithNewStateAndCount()
        {
            favoriteService.Setup(f => f.ToggleAsync(UserId, 1)).ReturnsAsync(true);
            favoriteService.Setup(f => f.CountForRecipeAsync(1)).ReturnsAsync(3);
            var controller = CreateController(ajax: true);

            var result = await controller.Toggle(1, null);

            var json = Assert.IsType<JsonResult>(result);
            Assert.Equal(true, Property(json.Value!, "isFavorite"));
            Assert.Equal(3, Property(json.Value!, "count"));
        }

        [Fact]
        public async Task Toggle_UnknownRecipe_ReturnsNotFound()
        {
            favoriteService.Setup(f => f.ToggleAsync(UserId, 9999)).ReturnsAsync((bool?)null);
            var controller = CreateController(ajax: true);

            Assert.IsType<NotFoundResult>(await controller.Toggle(9999, null));
        }

        [Fact]
        public async Task Toggle_NonAjaxWithLocalReturnUrl_RedirectsBackThere()
        {
            favoriteService.Setup(f => f.ToggleAsync(UserId, 1)).ReturnsAsync(false);
            var controller = CreateController(ajax: false);

            var result = await controller.Toggle(1, "/Recipe/Details/1");

            var redirect = Assert.IsType<LocalRedirectResult>(result);
            Assert.Equal("/Recipe/Details/1", redirect.Url);
            Assert.Equal("Removed from your favourites.", controller.TempData["Info"]);
        }

        [Fact]
        public async Task Toggle_NonAjaxWithExternalReturnUrl_FallsBackToDetails()
        {
            favoriteService.Setup(f => f.ToggleAsync(UserId, 1)).ReturnsAsync(true);
            var controller = CreateController(ajax: false);

            var result = await controller.Toggle(1, "https://evil.example.com/");

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Details", redirect.ActionName);
            Assert.Equal("Recipe", redirect.ControllerName);
            Assert.Equal(1, redirect.RouteValues!["id"]);
        }
    }
}
