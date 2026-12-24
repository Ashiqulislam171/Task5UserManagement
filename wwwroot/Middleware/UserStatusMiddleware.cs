using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Task5UserManagement.Models;

namespace Task5UserManagement.Middleware
{
    public class UserStatusMiddleware
    {
        private readonly RequestDelegate _next;

        public UserStatusMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(
            HttpContext context,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            var path = context.Request.Path;

            bool isLoginOrRegister =
                path.StartsWithSegments("/Account/Login") ||
                path.StartsWithSegments("/Account/Register");

            if (context.User.Identity?.IsAuthenticated == true &&
                !isLoginOrRegister)
            {
                var userId = context.User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                var user = userId == null
                    ? null
                    : await userManager.FindByIdAsync(userId);

                if (user == null || user.Status == "Blocked")
                {
                    await signInManager.SignOutAsync();
                    context.Response.Redirect("/Account/Login");
                    return;
                }
            }

            await _next(context);
        }
    }
}
