using SocialMediaApp.Application.Abstraction.Results.Errors;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using System.Text.Json;
using SocialMediaApp.Core.Entities.Identity;

namespace SocialMediaApp.API.Middlewares
{
    public class ActiveUserMiddleware : IMiddleware
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ActiveUserMiddleware(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (!string.IsNullOrEmpty(userId))
                {
                    var user = await _userManager.FindByIdAsync(userId);

                    if (user == null || !user.LockoutEnabled || (user.LockoutEnd.HasValue && user.LockoutEnd > DateTimeOffset.UtcNow) || !user.IsActive || !user.EmailConfirmed)
                    {
                        await context.SignOutAsync(IdentityConstants.ApplicationScheme);

                        context.Response.StatusCode = 401;
                        context.Response.ContentType = "application/json";

                        var response = new
                        {
                            isSuccess = false,
                            error = new Error("", "Your account has been deactivated or removed or email not confirmed.", ErrorType.Unauthorized)
                        };

                        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
                        return;
                    }
                }
            }

            await next(context);
        }
    }
}
