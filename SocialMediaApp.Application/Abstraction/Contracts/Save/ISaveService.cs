using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Save;
using SocialMediaApp.Core.Entities._Common.Enums;
using System.Security.Claims;

namespace SocialMediaApp.Application.Abstraction.Contracts.Save
{
    public interface ISaveService
    {
        Task<Result> GetSavedItemForUserAsync(ClaimsPrincipal claimsPrincipal, ContentType? contentType = null, CancellationToken cancellationToken = default);
        Task<Result<SaveToggleResponseDto>> ToggleSaveItemAsync(ClaimsPrincipal claimsPrincipal, SaveItemDto dto, CancellationToken cancellationToken = default);
    }
}
