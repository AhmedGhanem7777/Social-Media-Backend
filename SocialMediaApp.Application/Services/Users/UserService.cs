using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using SocialMediaApp.Application.Abstraction.Contracts.Cache;
using SocialMediaApp.Application.Abstraction.Contracts.FileService;
using SocialMediaApp.Application.Abstraction.Contracts.User;
using SocialMediaApp.Application.Abstraction.Results.Errors;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Common;
using SocialMediaApp.Application.DTOs.User;
using SocialMediaApp.Application.Resources;
using SocialMediaApp.Core.Entities.Identity;
using SocialMediaApp.Core.Specifications._Common.Feed;
using System.Security.Claims;

namespace SocialMediaApp.Application.Services.Users
{
    public class UserService(UserManager<ApplicationUser> _userManager, IMapper _mapper, ICacheService _cache, IFileService _fileService, IStringLocalizer<SharedResource> _localizer) : IUserService
    {
        private string GetUserProfileCacheKey(string userId) => $"user-profile-{userId}";
        private string GetUserSearchCacheKey(string query, int pageIndex, int pageSize) => $"user-search-{query}-p{pageIndex}-s{pageSize}";

        // Retrieves full public profile details for a specific user, including address and links.
        public async Task<Result> GetUserProfileDetailsAsync(string userId, CancellationToken cancellationToken = default)
        {
            var cacheKey = GetUserProfileCacheKey(userId);

            return await _cache.GetOrCreateAsync(cacheKey, async () =>
            {
                // Load user with navigation properties
                var user = await _userManager.Users
                    .Include(u => u.SocialLinks)
                    .Include(u => u.Address)
                    .Include(u => u.Posts)
                    .Include(u => u.Followers)
                    .Include(u => u.Following)
                    .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

                if (user == null) return Result.Failure(Error.NotFound(_localizer["User.NotFound"]));

                // Map to response DTO
                var dto = _mapper.Map<UserToReturnDto>(user);
                return Result.Success(dto);
            }, TimeSpan.FromMinutes(30));
        }

        // Updates the authenticated user's profile information, including image uploads.
        public async Task<Result> UpdateUserProfileAsync(ClaimsPrincipal claimsPrincipal, UpdateUserDto dto, CancellationToken cancellationToken = default)
        {
            // Verify authorized user
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Result.Failure(Error.Unauthorized);

            var user = await _userManager.Users
                .Include(u => u.SocialLinks)
                .Include(u => u.Address)
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

            if (user == null) return Result.Failure(Error.NotFound(_localizer["User.NotFound"]));

            // Update basic fields
            if (!string.IsNullOrWhiteSpace(dto.DisplayName)) user.DisplayName = dto.DisplayName;
            if (!string.IsNullOrWhiteSpace(dto.Bio)) user.Bio = dto.Bio;

            // Handle profile picture update
            if (dto.ProfilePicture != null)
            {
                if (!string.IsNullOrEmpty(user.ProfilePicture))
                    await _fileService.DeleteFileAsync(user.ProfilePicture);
                
                var uploadResult = await _fileService.UploadImageAsync(dto.ProfilePicture);
                if (uploadResult.IsSuccess) user.ProfilePicture = uploadResult.Data;
            }

            // Handle cover picture update
            if (dto.CoverPicture != null)
            {
                if (!string.IsNullOrEmpty(user.CoverPicture))
                    await _fileService.DeleteFileAsync(user.CoverPicture);

                var uploadResult = await _fileService.UploadImageAsync(dto.CoverPicture);
                if (uploadResult.IsSuccess) user.CoverPicture = uploadResult.Data;
            }

            // Update address details
            if (dto.Address != null)
            {
                user.Address ??= new Address();
                if (!string.IsNullOrWhiteSpace(dto.Address.Country)) user.Address.Country = dto.Address.Country;
                if (!string.IsNullOrWhiteSpace(dto.Address.City)) user.Address.City = dto.Address.City;
            }

            // Commit changes to identity store
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded) return Result.Failure(Error.BadRequest(result.Errors.First().Description));

            // Invalidate cache
            _cache.Remove(GetUserProfileCacheKey(userId));

            return Result.Success(_mapper.Map<UserToReturnDto>(user));
        }

        // Searches for users by username or display name with pagination support.
        public async Task<Result> SearchUserAsync(ClaimsPrincipal claimsPrincipal ,string query, PagingSpecParams pagingSpecParams, CancellationToken cancellationToken = default)
        {
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            var cacheKey = GetUserSearchCacheKey(query, pagingSpecParams.PageIndex, pagingSpecParams.PageSize);

            return await _cache.GetOrCreateAsync(cacheKey, async () =>
            {
                var usersQuery = _userManager.Users.AsQueryable();

                // Apply filter based on search query
                if (!string.IsNullOrWhiteSpace(query))
                    usersQuery = usersQuery.Where(u => u.UserName!.Contains(query) || u.DisplayName.Contains(query));

                // Paginate results excluding the current user
                var count = await usersQuery.Where(u => u.Id != userId).CountAsync(cancellationToken);
                var pagedUsers = await usersQuery
                    .Where(u => u.Id != userId)
                    .OrderBy(u => u.UserName)
                    .Skip((pagingSpecParams.PageIndex - 1) * pagingSpecParams.PageSize)
                    .Take(pagingSpecParams.PageSize)
                    .ToListAsync(cancellationToken);

                var dtos = _mapper.Map<IReadOnlyList<SearchUserDto>>(pagedUsers);
                return Result.Success(new Pagination<SearchUserDto>(pagingSpecParams.PageIndex, pagingSpecParams.PageSize, count, dtos));
            }, TimeSpan.FromMinutes(10));
        }

        // Updates the collection of social media links for the authenticated user.
        public async Task<Result> UpdateSocialLinksAsync(ClaimsPrincipal claimsPrincipal, List<UpdateSocialLinkDto> socialLinks, CancellationToken cancellationToken = default)
        {
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Result.Failure(Error.Unauthorized);

            var user = await _userManager.Users
                .Include(u => u.SocialLinks)
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

            if (user == null) return Result.Failure(Error.NotFound(_localizer["User.NotFound"]));

            // Repopulate user's social links
            user.SocialLinks.Clear();
            foreach (var link in socialLinks)
            {
                user.SocialLinks.Add(new SocialLink
                {
                    Platform = link.Platform,
                    Url = link.Url,
                    UserId = user.Id
                });
            }

            // Persist updates
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded) return Result.Failure(Error.BadRequest(result.Errors.First().Description));

            // Invalidate cache
            _cache.Remove(GetUserProfileCacheKey(userId));

            var dtos = _mapper.Map<List<SocialLinkToReturnDto>>(user.SocialLinks);
            return Result.Success(dtos);
        }
    }
}
