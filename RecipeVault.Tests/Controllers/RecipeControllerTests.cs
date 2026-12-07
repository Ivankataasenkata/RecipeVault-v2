using Microsoft.AspNetCore.Mvc;
using Moq;
using RecipeVault.Controllers;
using RecipeVault.Services.Interfaces;
using RecipeVault.Tests.Helpers;
using RecipeVault.ViewModels.Recipe;

namespace RecipeVault.Tests.Controllers
{
    public class RecipeControllerTests
    {
        private const string OwnerId = "owner";
        private const string OtherId = "someone-else";

        private readonly Mock<IRecipeService> recipeService = new();
        private readonly Mock<IFavoriteService> favoriteService = new();

        private RecipeController CreateController(System.Security.Claims.ClaimsPrincipal principal)
        {
            var controller = new RecipeController(recipeService.Object, favoriteService.Object);
            ControllerTestHelper.Attach(controller, principal);
            return controller;
        }

        private static ICollection<CuisineDropdownViewModel> Cuisines() => new List<CuisineDropdownViewModel>
        {
            new CuisineDropdownViewModel { Id = 1, Name = "Italian" }
        };

        // ---------- Index ----------

        [Fact]
        public async Task Index_ReturnsViewWithTheQueryModelFilledByTheService()
        {
            var query = new RecipeAllQueryModel { SearchTerm = "pasta" };
            recipeService.Setup(s => s.GetAllAsync(query)).ReturnsAsync(query);
            var controller = CreateController(ControllerTestHelper.Anonymous());

            var result = await controller.Index(query);

            var view = Assert.IsType<ViewResult>(result);
            Assert.Same(query, view.Model);
            recipeService.Verify(s => s.GetAllAsync(query), Times.Once);
        }

        // ---------- Details ----------

        [Fact]
        public async Task Details_UnknownRecipe_ReturnsNotFound()
        {
            recipeService.Setup(s => s.GetDetailsAsync(9999)).ReturnsAsync((RecipeDetailsViewModel?)null);
            var controller = CreateController(ControllerTestHelper.Anonymous());

            var result = await controller.Details(9999);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Details_Anonymous_DoesNotAskWhetherItIsAFavorite()
        {
            recipeService.Setup(s => s.GetDetailsAsync(1)).ReturnsAsync(new RecipeDetailsViewModel { Id = 1, Title = "X" });
            var controller = CreateController(ControllerTestHelper.Anonymous());

            var result = await controller.Details(1);

            var model = Assert.IsType<RecipeDetailsViewModel>(Assert.IsType<ViewResult>(result).Model);
            Assert.False(model.IsFavorite);
            favoriteService.Verify(f => f.IsFavoriteAsync(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task Details_SignedIn_SetsIsFavoriteForThatUser()
        {
            recipeService.Setup(s => s.GetDetailsAsync(1)).ReturnsAsync(new RecipeDetailsViewModel { Id = 1, Title = "X" });
            favoriteService.Setup(f => f.IsFavoriteAsync(OwnerId, 1)).ReturnsAsync(true);
            var controller = CreateController(ControllerTestHelper.SignedIn(OwnerId));

            var result = await controller.Details(1);

            var model = Assert.IsType<RecipeDetailsViewModel>(Assert.IsType<ViewResult>(result).Model);
            Assert.True(model.IsFavorite);
        }

        // ---------- Create ----------

        [Fact]
        public async Task CreateGet_ReturnsEmptyFormFromService()
        {
            var form = new RecipeFormViewModel { Cuisines = Cuisines() };
            recipeService.Setup(s => s.GetEmptyFormAsync()).ReturnsAsync(form);
            var controller = CreateController(ControllerTestHelper.SignedIn(OwnerId));

            var result = await controller.Create();

            Assert.Same(form, Assert.IsType<ViewResult>(result).Model);
        }

        [Fact]
        public async Task CreatePost_InvalidModel_ReturnsViewWithCuisinesReloadedAndDoesNotSave()
        {
            recipeService.Setup(s => s.GetCuisinesAsync()).ReturnsAsync(Cuisines());
            var controller = CreateController(ControllerTestHelper.SignedIn(OwnerId));
            controller.ModelState.AddModelError("Title", "Required");
            var form = new RecipeFormViewModel();

            var result = await controller.Create(form);

            var view = Assert.IsType<ViewResult>(result);
            Assert.Same(form, view.Model);
            Assert.Single(form.Cuisines);
            recipeService.Verify(s => s.CreateAsync(It.IsAny<RecipeFormViewModel>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task CreatePost_ValidModel_SavesWithCurrentUserAndRedirectsToDetails()
        {
            var form = new RecipeFormViewModel { Title = "New" };
            recipeService.Setup(s => s.CreateAsync(form, OwnerId)).ReturnsAsync(42);
            var controller = CreateController(ControllerTestHelper.SignedIn(OwnerId));

            var result = await controller.Create(form);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(RecipeController.Details), redirect.ActionName);
            Assert.Equal(42, redirect.RouteValues!["id"]);
        }

        // ---------- Edit: ownership ----------

        [Fact]
        public async Task EditGet_UnknownRecipe_ReturnsNotFound()
        {
            recipeService.Setup(s => s.GetAuthorIdAsync(9999)).ReturnsAsync((string?)null);
            var controller = CreateController(ControllerTestHelper.SignedIn(OwnerId));

            Assert.IsType<NotFoundResult>(await controller.Edit(9999));
        }

        [Fact]
        public async Task EditGet_NotTheAuthorAndNotAdmin_ReturnsForbid()
        {
            recipeService.Setup(s => s.GetAuthorIdAsync(1)).ReturnsAsync(OwnerId);
            var controller = CreateController(ControllerTestHelper.SignedIn(OtherId));

            Assert.IsType<ForbidResult>(await controller.Edit(1));
            recipeService.Verify(s => s.GetForEditAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task EditGet_Author_ReturnsFormView()
        {
            var form = new RecipeFormViewModel { Title = "Mine" };
            recipeService.Setup(s => s.GetAuthorIdAsync(1)).ReturnsAsync(OwnerId);
            recipeService.Setup(s => s.GetForEditAsync(1)).ReturnsAsync(form);
            var controller = CreateController(ControllerTestHelper.SignedIn(OwnerId));

            var result = await controller.Edit(1);

            Assert.Same(form, Assert.IsType<ViewResult>(result).Model);
        }

        [Fact]
        public async Task EditGet_Administrator_MayEditAnyRecipe()
        {
            var form = new RecipeFormViewModel { Title = "Not mine" };
            recipeService.Setup(s => s.GetAuthorIdAsync(1)).ReturnsAsync(OwnerId);
            recipeService.Setup(s => s.GetForEditAsync(1)).ReturnsAsync(form);
            var controller = CreateController(ControllerTestHelper.SignedIn(OtherId, isAdministrator: true));

            var result = await controller.Edit(1);

            Assert.IsType<ViewResult>(result);
        }

        [Fact]
        public async Task EditPost_InvalidModel_ReturnsViewWithCuisines()
        {
            recipeService.Setup(s => s.GetAuthorIdAsync(1)).ReturnsAsync(OwnerId);
            recipeService.Setup(s => s.GetCuisinesAsync()).ReturnsAsync(Cuisines());
            var controller = CreateController(ControllerTestHelper.SignedIn(OwnerId));
            controller.ModelState.AddModelError("Title", "Required");
            var form = new RecipeFormViewModel();

            var result = await controller.Edit(1, form);

            Assert.IsType<ViewResult>(result);
            Assert.Single(form.Cuisines);
            recipeService.Verify(s => s.EditAsync(It.IsAny<int>(), It.IsAny<RecipeFormViewModel>()), Times.Never);
        }

        [Fact]
        public async Task EditPost_Author_SavesAndRedirectsToDetails()
        {
            var form = new RecipeFormViewModel { Title = "Changed" };
            recipeService.Setup(s => s.GetAuthorIdAsync(1)).ReturnsAsync(OwnerId);
            recipeService.Setup(s => s.EditAsync(1, form)).ReturnsAsync(true);
            var controller = CreateController(ControllerTestHelper.SignedIn(OwnerId));

            var result = await controller.Edit(1, form);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(RecipeController.Details), redirect.ActionName);
            Assert.Equal(1, redirect.RouteValues!["id"]);
        }

        [Fact]
        public async Task EditPost_OtherUser_IsForbiddenAndNothingIsSaved()
        {
            recipeService.Setup(s => s.GetAuthorIdAsync(1)).ReturnsAsync(OwnerId);
            var controller = CreateController(ControllerTestHelper.SignedIn(OtherId));

            var result = await controller.Edit(1, new RecipeFormViewModel { Title = "Hacked" });

            Assert.IsType<ForbidResult>(result);
            recipeService.Verify(s => s.EditAsync(It.IsAny<int>(), It.IsAny<RecipeFormViewModel>()), Times.Never);
        }

        // ---------- Delete ----------

        [Fact]
        public async Task DeleteGet_Author_ShowsConfirmationWithDetails()
        {
            var details = new RecipeDetailsViewModel { Id = 1, Title = "Mine" };
            recipeService.Setup(s => s.GetAuthorIdAsync(1)).ReturnsAsync(OwnerId);
            recipeService.Setup(s => s.GetDetailsAsync(1)).ReturnsAsync(details);
            var controller = CreateController(ControllerTestHelper.SignedIn(OwnerId));

            var result = await controller.Delete(1);

            Assert.Same(details, Assert.IsType<ViewResult>(result).Model);
        }

        [Fact]
        public async Task DeleteConfirmed_Author_DeletesAndRedirectsToIndex()
        {
            recipeService.Setup(s => s.GetAuthorIdAsync(1)).ReturnsAsync(OwnerId);
            recipeService.Setup(s => s.DeleteAsync(1)).ReturnsAsync(true);
            var controller = CreateController(ControllerTestHelper.SignedIn(OwnerId));

            var result = await controller.DeleteConfirmed(1);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(RecipeController.Index), redirect.ActionName);
            recipeService.Verify(s => s.DeleteAsync(1), Times.Once);
        }

        [Fact]
        public async Task DeleteConfirmed_OtherUser_IsForbiddenAndNothingIsDeleted()
        {
            recipeService.Setup(s => s.GetAuthorIdAsync(1)).ReturnsAsync(OwnerId);
            var controller = CreateController(ControllerTestHelper.SignedIn(OtherId));

            Assert.IsType<ForbidResult>(await controller.DeleteConfirmed(1));
            recipeService.Verify(s => s.DeleteAsync(It.IsAny<int>()), Times.Never);
        }
    }
}
