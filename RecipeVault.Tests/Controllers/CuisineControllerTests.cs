using Microsoft.AspNetCore.Mvc;
using Moq;
using RecipeVault.Controllers;
using RecipeVault.Services.Interfaces;
using RecipeVault.ViewModels.Cuisine;

namespace RecipeVault.Tests.Controllers
{
    public class CuisineControllerTests
    {
        private readonly Mock<ICuisineService> cuisineService = new();

        [Fact]
        public async Task Index_ReturnsViewWithAllCuisines()
        {
            var cuisines = new List<CuisineAllViewModel>
            {
                new CuisineAllViewModel { Id = 1, Name = "Italian", RecipeCount = 2 },
                new CuisineAllViewModel { Id = 2, Name = "Bulgarian", RecipeCount = 1 }
            };
            cuisineService.Setup(s => s.AllAsync()).ReturnsAsync(cuisines);
            var controller = new CuisineController(cuisineService.Object);

            var result = await controller.Index();

            var view = Assert.IsType<ViewResult>(result);
            Assert.Same(cuisines, view.Model);
        }

        [Fact]
        public async Task Details_ExistingCuisine_ReturnsViewWithModel()
        {
            var details = new CuisineDetailsViewModel { Id = 1, Name = "Italian" };
            cuisineService.Setup(s => s.DetailsAsync(1)).ReturnsAsync(details);
            var controller = new CuisineController(cuisineService.Object);

            var result = await controller.Details(1);

            Assert.Same(details, Assert.IsType<ViewResult>(result).Model);
        }

        [Fact]
        public async Task Details_UnknownCuisine_ReturnsNotFound()
        {
            cuisineService.Setup(s => s.DetailsAsync(9999)).ReturnsAsync((CuisineDetailsViewModel?)null);
            var controller = new CuisineController(cuisineService.Object);

            Assert.IsType<NotFoundResult>(await controller.Details(9999));
        }
    }
}
