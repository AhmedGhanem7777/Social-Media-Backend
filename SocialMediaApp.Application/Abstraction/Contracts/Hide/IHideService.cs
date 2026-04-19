using System;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Hide;
using System.Security.Claims;

namespace SocialMediaApp.Application.Abstraction.Contracts.Hide
{
    public interface IHideService
    {
        Task<Result> ToggleHideItemAsync(ClaimsPrincipal claimsPrincipal, HideItemDto dto, CancellationToken cancellationToken = default);
        Task<Result> GetHiddenItemsAsync(ClaimsPrincipal claimsPrincipal, CancellationToken cancellationToken = default);
    }
}
