using Microsoft.AspNetCore.Http;
using SocialMediaApp.Application.Abstraction.Contracts.LoggedInUserService;
using System.Security.Claims;

namespace SocialMediaApp.Infrastructure.Services.LoggedInUserService
{
    public class LoggedInUserService : ILoggedInUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LoggedInUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        // Extracts the unique user identifier (NameIdentifier claim) of the current user.
        public string? UserId => _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    }
}
