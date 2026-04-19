using AutoMapper;
using Microsoft.Extensions.Localization;
using SocialMediaApp.Application.Abstraction.Contracts.Hide;
using SocialMediaApp.Application.Abstraction.Results.Errors;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Hide;
using SocialMediaApp.Application.Resources;
using SocialMediaApp.Core.Contracts.UnitOfWork;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.HiddenItems;
using SocialMediaApp.Core.Entities.Posts;
using SocialMediaApp.Core.Entities.Reels;
using SocialMediaApp.Core.Entities.Stories;
using SocialMediaApp.Core.Specifications.HiddenItems;
using System.Security.Claims;

namespace SocialMediaApp.Application.Services.Hide
{
    public class HideService(IUnitOfWork _unitOfWork, IMapper _mapper, IStringLocalizer<SharedResource> _localizer) : IHideService
    {
        // Toggles the hidden status of a post, reel, or story for the authenticated user.
        public async Task<Result> ToggleHideItemAsync(ClaimsPrincipal claimsPrincipal, HideItemDto dto, CancellationToken cancellationToken = default)
        {
            // Verify authorized user
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Result.Failure(Error.Unauthorized);

            // Ensure the target content exists
            bool exists = dto.ContentType switch
            {
                ContentType.Post => await _unitOfWork.GetRepository<Post, int>().AnyAsync(p => p.Id == dto.ContentId, cancellationToken),
                ContentType.Reel => await _unitOfWork.GetRepository<Reel, int>().AnyAsync(r => r.Id == dto.ContentId, cancellationToken),
                ContentType.Story => await _unitOfWork.GetRepository<Story, int>().AnyAsync(s => s.Id == dto.ContentId, cancellationToken),
                _ => false
            };

            if (!exists) return Result.Failure(Error.NotFound(_localizer["Report.ContentNotFound"]));

            // Check for existing hide record
            var spec = new GetHiddenItemByUserSpec(userId, dto.ContentId, dto.ContentType);
            var hiddenItem = await _unitOfWork.GetRepository<HiddenItem, int>().GetByIdWithSpecAsync(spec, cancellationToken: cancellationToken);

            if (hiddenItem != null)
            {
                // Toggle status between Hidden and Visible
                hiddenItem.Status = hiddenItem.Status == HideStatus.Hidden ? HideStatus.Visible : HideStatus.Hidden;
                _unitOfWork.GetRepository<HiddenItem, int>().Update(hiddenItem);
                var toggleResult = await _unitOfWork.CompleteAsync(cancellationToken);
                
                string message = hiddenItem.Status == HideStatus.Hidden ? _localizer["Hide.Hidden"] : _localizer["Hide.Unhidden"];
                return toggleResult > 0 ? Result.Success(message) : Result.Failure(Error.InternalServerError);
            }
            else
            {
                // Create new hide record
                var newHiddenItem = new HiddenItem
                {
                    UserId = userId,
                    ContentId = dto.ContentId,
                    ContentType = dto.ContentType,
                    Status = HideStatus.Hidden,
                    HiddenAt = DateTime.UtcNow
                };
                await _unitOfWork.GetRepository<HiddenItem, int>().AddAsync(newHiddenItem, cancellationToken);
            }

            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            return result > 0 ? Result.Success() : Result.Failure(Error.InternalServerError);
        }

        // Retrieves all items that have been hidden by the authenticated user.
        public async Task<Result> GetHiddenItemsAsync(ClaimsPrincipal claimsPrincipal, CancellationToken cancellationToken = default)
        {
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Result.Failure(Error.Unauthorized);

            // Fetch hidden items using user-specific specification
            var spec = new GetHiddenItemsSpecification(userId);
            var items = await _unitOfWork.GetRepository<HiddenItem, int>().GetAllWithSpecAsync(spec, cancellationToken: cancellationToken);
            var dtos = _mapper.Map<IReadOnlyList<HiddenItemToReturnDto>>(items);

            return Result.Success(dtos);
        }
    }
}
