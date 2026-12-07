using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;

using static RecipeVault.Common.ValidationConstants;

namespace RecipeVault.Tests.Helpers
{
    // Gives a controller under test an HttpContext with a signed-in (or anonymous) user,
    // plus TempData and a Url helper, so actions that read User / TempData / Url can run.
    public static class ControllerTestHelper
    {
        public static ClaimsPrincipal Anonymous() => new ClaimsPrincipal(new ClaimsIdentity());

        public static ClaimsPrincipal SignedIn(string userId, bool isAdministrator = false)
        {
            var claims = new List<Claim> { new Claim(ClaimTypes.NameIdentifier, userId) };
            if (isAdministrator)
            {
                claims.Add(new Claim(ClaimTypes.Role, AdministratorRoleName));
            }

            return new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth"));
        }

        public static DefaultHttpContext Attach(Controller controller, ClaimsPrincipal principal, bool ajax = false)
        {
            var httpContext = new DefaultHttpContext { User = principal };
            if (ajax)
            {
                httpContext.Request.Headers["X-Requested-With"] = "XMLHttpRequest";
            }

            controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
            controller.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());

            var url = new Mock<IUrlHelper>();
            url.Setup(u => u.IsLocalUrl(It.IsAny<string?>())).Returns<string?>(s => s != null && s.StartsWith("/"));
            controller.Url = url.Object;

            return httpContext;
        }
    }
}
