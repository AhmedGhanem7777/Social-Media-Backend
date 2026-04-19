using AutoMapper;
using Microsoft.Extensions.Localization;
using SocialMediaApp.Application.Abstraction.Contracts.Save;
using SocialMediaApp.Application.Abstraction.Results.Errors;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Save;
using SocialMediaApp.Application.Resources;
using SocialMediaApp.Core.Contracts.UnitOfWork;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.SavedItems;
using SocialMediaApp.Core.Specifications.Save;
using System.Security.Claims;

using SocialMediaApp.Application.Abstraction.Contracts.Cache;
using SocialMediaApp.Core.Entities.Posts;
using SocialMediaApp.Core.Entities.Reels;

namespace SocialMediaApp.Application.Services.Save
{
    public class SaveService(IUnitOfWork _unitOfWork, IMapper _mapper, IStringLocalizer<SharedResource> _localizer, ICacheService _cache) : ISaveService
    {
        // Retrieves a filtered list of content items saved by the authenticated user.
        public async Task<Result> GetSavedItemForUserAsync(ClaimsPrincipal claimsPrincipal, ContentType? contentType = null, CancellationToken cancellationToken = default)
        {
            // Verify authorized user
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Result.Failure(Error.Unauthorized);

            // Fetch saved items using content-specific specification
            var spec = new SavedItemsForUserWithContentSpecification(userId, contentType);
            var savedItems = await _unitOfWork.GetRepository<SavedItem, int>().GetAllWithSpecAsync(spec, cancellationToken: cancellationToken);
             
            // Map entities to return-optimized DTOs
            var dtos = _mapper.Map<IReadOnlyList<SaveItemsToReturnDto>>(savedItems, o => o.Items["CurrentUserId"] = userId);
            return Result.Success(dtos);
        }

        // Toggles the saved status of a content item (Post or Reel) for the authenticated user.
        public async Task<Result<SaveToggleResponseDto>> ToggleSaveItemAsync(ClaimsPrincipal claimsPrincipal, SaveItemDto dto, CancellationToken cancellationToken = default)
        {
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Result.Failure<SaveToggleResponseDto>(Error.Unauthorized);

            // Stories cannot be saved due to their temporary nature
            if (dto.ContentType == ContentType.Story)
                return Result.Failure<SaveToggleResponseDto>(Error.BadRequest(_localizer["Save.StoriesNotSupported"]));

            string? authorId = null;
            if (dto.ContentType == ContentType.Post)
            {
                var post = await _unitOfWork.GetRepository<Post, int>().GetByIdAsync(dto.ContentId);
                authorId = post?.UserId;
            }
            else if (dto.ContentType == ContentType.Reel)
            {
                var reel = await _unitOfWork.GetRepository<Reel, int>().GetByIdAsync(dto.ContentId);
                authorId = reel?.UserId;
            }

            // Check for existing save record
            var spec = new GetSavedItemByUserIdAndContentSpec(userId, dto.ContentId, dto.ContentType);
            var existingSave = await _unitOfWork.GetRepository<SavedItem, int>().GetByIdWithSpecAsync(spec, cancellationToken);

            bool success = false;
            string message = string.Empty;

            if (existingSave != null)
            {
                // Toggle between Saved and Unsaved status
                existingSave.Status = existingSave.Status == SaveStatus.Saved ? SaveStatus.Unsaved : SaveStatus.Saved;
                _unitOfWork.GetRepository<SavedItem, int>().Update(existingSave);
                success = await _unitOfWork.CompleteAsync(cancellationToken) > 0;
                message = existingSave.Status == SaveStatus.Saved ? _localizer["Save.Saved"] : _localizer["Save.Unsaved"];
            }
            else
            {
                // Create new save record if not found
                var save = new SavedItem
                {
                    UserId = userId,
                    ContentType = dto.ContentType,
                    PostId = dto.ContentType == ContentType.Post ? dto.ContentId : null,
                    ReelId = dto.ContentType == ContentType.Reel ? dto.ContentId : null,
                    Status = SaveStatus.Saved,
                    SavedAt = DateTime.UtcNow
                };

                await _unitOfWork.GetRepository<SavedItem, int>().AddAsync(save, cancellationToken);
                success = await _unitOfWork.CompleteAsync(cancellationToken) > 0;
                message = _localizer["Save.Saved"];
            }

            if (success)
            {
                // Invalidate caches
                if (dto.ContentType == ContentType.Post)
                {
                    _cache.Remove($"post-details-{dto.ContentId}-viewer-{userId}");
                    if (authorId != null)
                    {
                        _cache.Remove($"posts-user-{authorId}-viewer-{userId}-p1-s5");
                        _cache.Remove($"posts-user-{authorId}-viewer-{userId}-p1-s10");
                    }
                }
                else if (dto.ContentType == ContentType.Reel)
                {
                    _cache.Remove($"reel-details-{dto.ContentId}-viewer-{userId}");
                    if (authorId != null)
                    {
                        _cache.Remove($"reels-user-{authorId}-viewer-{userId}-p1-s5");
                        _cache.Remove($"reels-user-{authorId}-viewer-{userId}-p1-s10");
                    }
                }

                // Get the total number of saves for this content
                var countSpec = new GetSavesCountForContentSpec(dto.ContentId, dto.ContentType);
                var savesCount = await _unitOfWork.GetRepository<SavedItem, int>().CountAsync(countSpec, cancellationToken);
                return Result.Success(new SaveToggleResponseDto { SavesCount = savesCount, Message = message });
            }

            return Result.Failure<SaveToggleResponseDto>(Error.InternalServerError);
        }
    }
}
