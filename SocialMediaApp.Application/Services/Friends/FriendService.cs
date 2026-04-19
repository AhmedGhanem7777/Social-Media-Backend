using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using SocialMediaApp.Application.Abstraction.Contracts.Friend;
using SocialMediaApp.Application.Abstraction.Contracts.Notification;
using SocialMediaApp.Application.Abstraction.Results.Errors;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Common;
using SocialMediaApp.Application.DTOs.Friend;
using SocialMediaApp.Application.Helpers;
using SocialMediaApp.Application.Resources;
using SocialMediaApp.Application.Utilities;
using SocialMediaApp.Core.Contracts.UnitOfWork;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Follows;
using SocialMediaApp.Core.Entities.Friends;
using SocialMediaApp.Core.Entities.Identity;
using SocialMediaApp.Core.Specifications._Common.Feed;
using SocialMediaApp.Core.Specifications.Follows;
using SocialMediaApp.Core.Specifications.Friends;
using System.Security.Claims;

namespace SocialMediaApp.Application.Services.Friends
{
    public class FriendService(IUnitOfWork _unitOfWork, IMapper _mapper, IMailService _mailService, UserManager<ApplicationUser> _userManager, INotificationService _notificationService, IStringLocalizer<SharedResource> _localizer) : IFriendService
    {
        public async Task<Result> GetFriendsAsync(string userId, PagingSpecParams specParams, CancellationToken cancellationToken = default)
        {
            if (userId is null) return Result.Failure(Error.Unauthorized);

            var spec = new MyFriendsSpecification(userId, specParams.PageIndex, specParams.PageSize);
            var friends = await _unitOfWork.GetRepository<Friend, int>().GetAllWithSpecAsync(spec, cancellationToken: cancellationToken);
            var count = await _unitOfWork.GetRepository<Friend, int>().CountAsync(new MyFriendsCountSpecification(userId), cancellationToken);

            var dtos = _mapper.Map<IReadOnlyList<FriendsToReturnDto>>(friends, o =>
            {
                o.Items["CurrentUserId"] = userId;
            });

            // Populate mutual friends count relative to the provided userId
            var targetIds = dtos.Select(d => d.UserId).ToList();
            var mutualCounts = await GetMutualFriendsCountsAsync(userId, targetIds, cancellationToken);
            foreach (var dto in dtos)
            {
                if (mutualCounts.TryGetValue(dto.UserId, out var mCount))
                    dto.MutualFriends = mCount;
            }

            return Result.Success(new Pagination<FriendsToReturnDto>(specParams.PageIndex, specParams.PageSize, count, dtos));
        }

        public async Task<Result> SendFriendRequestAsync(ClaimsPrincipal userPrincipal, string addresseeId, CancellationToken cancellationToken = default)
        {
                var requesterId = userPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
                if (requesterId == null)
                    return Result.Failure(Error.Unauthorized);

                if (requesterId == addresseeId)
                    return Result.Failure(Error.BadRequest(_localizer["Friend.RequestSelf"]));

                var addressee = await _userManager.FindByIdAsync(addresseeId);
                if (addressee is null)
                    return Result.Failure(Error.NotFound(_localizer["User.NotFound"]));

                var repo = _unitOfWork.GetRepository<Friend, int>();

                var existingFriend = await repo.FirstOrDefaultAsync(f =>
                    (f.RequesterId == requesterId && f.AddresseeId == addresseeId) ||
                    (f.RequesterId == addresseeId && f.AddresseeId == requesterId),
                    cancellationToken);

                if (existingFriend is not null)
                {
                    if (existingFriend.Status == FriendStatus.Deleted || existingFriend.Status == FriendStatus.Declined)
                    {
                        existingFriend.Status = FriendStatus.Pending;
                        existingFriend.RequesterId = requesterId;
                        existingFriend.AddresseeId = addresseeId;
                        repo.Update(existingFriend);
                    }
                    else
                    {
                        return Result.Failure(Error.Conflict(_localizer["Friend.AlreadyExists"]));
                    }
                }
                else
                {
                    var friend = new Friend
                    {
                        RequesterId = requesterId,
                        AddresseeId = addresseeId,
                        Status = FriendStatus.Pending
                    };
                    await repo.AddAsync(friend, cancellationToken);
                }

                var result = await _unitOfWork.CompleteAsync(cancellationToken);

                if (result > 0)
                {
                    await EnsureFollowingAsync(requesterId, addresseeId, cancellationToken);

                    await _mailService.SendAsync(new Email
                    {
                        To = addressee.Email!,
                        Subject = _localizer["Friend.EmailSubject"],
                        Body = _localizer["Friend.EmailBody"]
                    }, cancellationToken);

                    return Result.Success();
                }

                return Result.Failure(Error.InternalServerError);
        }

        public async Task<Result> AcceptFriendRequestAsync(ClaimsPrincipal userPrincipal, string requesterId, CancellationToken cancellationToken = default)
        {
            var addresseeId = userPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (addresseeId is null) return Result.Failure(Error.Unauthorized);

            var spec = new FriendByRequesterAndAddresseeSpecification(requesterId, addresseeId);
            var friend = await _unitOfWork.GetRepository<Friend, int>().GetByIdWithSpecAsync(spec, cancellationToken);

            if (friend is null)
                return Result.Failure(Error.NotFound(_localizer["Friend.RequestNotFound"]));

            if (friend.Status == FriendStatus.Accepted)
                return Result.Failure(Error.BadRequest(_localizer["Friend.AlreadyAccepted"]));

            if (friend.Status != FriendStatus.Pending)
                return Result.Failure(Error.NotFound(_localizer["Friend.RequestNotFound"]));

            friend.Status = FriendStatus.Accepted;

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result > 0)
            {
                // Create mutual follows after saving the accepted status
                await EnsureFollowingAsync(requesterId, addresseeId, cancellationToken);
                await EnsureFollowingAsync(addresseeId, requesterId, cancellationToken);
            }

            return result > 0 ? Result.Success() : Result.Failure(Error.InternalServerError);
        }

        public async Task<Result> RejectFriendRequestAsync(ClaimsPrincipal userPrincipal, string requesterId, CancellationToken cancellationToken = default)
        {
            var addresseeId = userPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (addresseeId is null) return Result.Failure(Error.Unauthorized);

            var spec = new FriendByRequesterAndAddresseeSpecification(requesterId, addresseeId);
            var friend = await _unitOfWork.GetRepository<Friend, int>().GetByIdWithSpecAsync(spec, cancellationToken);

            if (friend is null || friend.Status != FriendStatus.Pending)
                return Result.Failure(Error.NotFound(_localizer["Friend.RequestNotFound"]));

            friend.Status = FriendStatus.Declined;

            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            return result > 0 ? Result.Success() : Result.Failure(Error.InternalServerError);
        }

        public async Task<Result> UnfriendAsync(ClaimsPrincipal userPrincipal, string friendId, CancellationToken cancellationToken = default)
        {
            var userId = userPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Result.Failure(Error.Unauthorized);

            var friendshipSpec = new FriendByUserAndFriendSpecification(userId, friendId);
            var friendships = await _unitOfWork.GetRepository<Friend, int>().GetAllWithSpecAsync(friendshipSpec, cancellationToken: cancellationToken);
            var friendship = friendships.FirstOrDefault(f => f.RequesterId == friendId || f.AddresseeId == friendId);

            if (friendship is null) return Result.Failure(Error.NotFound(_localizer["Friend.NotFound"]));

            friendship.Status = FriendStatus.Deleted;
            _unitOfWork.GetRepository<Friend, int>().Update(friendship);

            // Remove mutual follows
            await RemoveFollowingAsync(userId, friendId, cancellationToken);
            await RemoveFollowingAsync(friendId, userId, cancellationToken);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            return result > 0 ? Result.Success() : Result.Failure(Error.InternalServerError);
        }

        public async Task<Result> GetFollowingAsync(string userId, PagingSpecParams specParams, CancellationToken cancellationToken = default)
        {
            var spec = new FollowingSpecification(userId, specParams.PageIndex, specParams.PageSize);
            var following = await _unitOfWork.GetRepository<Follow, int>().GetAllWithSpecAsync(spec, cancellationToken: cancellationToken);
            var count = await _unitOfWork.GetRepository<Follow, int>().CountAsync(new FollowingCountSpecification(userId), cancellationToken);

            var dtos = _mapper.Map<IReadOnlyList<UserFollowDto>>(following.Select(f => f.Following));

            // Populate mutual friends count
            var targetIds = dtos.Select(d => d.UserId).ToList();
            var mutualCounts = await GetMutualFriendsCountsAsync(userId, targetIds, cancellationToken);
            foreach (var dto in dtos)
            {
                if (mutualCounts.TryGetValue(dto.UserId, out var mCount))
                    dto.MutualFriends = mCount;
            }

            return Result.Success(new Pagination<UserFollowDto>(specParams.PageIndex, specParams.PageSize, count, dtos));
        }

        public async Task<Result> GetFollowersAsync(string userId, PagingSpecParams specParams, CancellationToken cancellationToken = default)
        {
            var spec = new FollowersSpecification(userId, specParams.PageIndex, specParams.PageSize);
            var followers = await _unitOfWork.GetRepository<Follow, int>().GetAllWithSpecAsync(spec, cancellationToken: cancellationToken);
            var count = await _unitOfWork.GetRepository<Follow, int>().CountAsync(new FollowersCountSpecification(userId), cancellationToken);

            var dtos = _mapper.Map<IReadOnlyList<UserFollowDto>>(followers.Select(f => f.Follower));

            // Populate mutual friends count
            var targetIds = dtos.Select(d => d.UserId).ToList();
            var mutualCounts = await GetMutualFriendsCountsAsync(userId, targetIds, cancellationToken);
            foreach (var dto in dtos)
            {
                if (mutualCounts.TryGetValue(dto.UserId, out var mCount))
                    dto.MutualFriends = mCount;
            }

            return Result.Success(new Pagination<UserFollowDto>(specParams.PageIndex, specParams.PageSize, count, dtos));
        }

        public async Task<Result> SuggestFriendsAsync(ClaimsPrincipal claimsPrincipal, PagingSpecParams specParams, CancellationToken cancellationToken = default)
        {
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Result.Failure(Error.Unauthorized);

            // Simple logic: users not current user and not friends/requested
            var existingRelations = await _unitOfWork.GetRepository<Friend, int>().GetAllWithSpecAsync(new ExistingRelationsSpecification(userId), cancellationToken: cancellationToken); 
            var excludedIds = existingRelations.Where(f => f.Status == FriendStatus.Pending || f.Status == FriendStatus.Accepted).SelectMany(f => new[] { f.RequesterId, f.AddresseeId }).Distinct().ToList();
            excludedIds.Add(userId);

            var query = _userManager.Users.Where(u => !excludedIds.Contains(u.Id));
            var count = await query.CountAsync(cancellationToken);
            var paged = await query.OrderBy(u => u.UserName)
                .Skip((specParams.PageIndex - 1) * specParams.PageSize)
                .Take(specParams.PageSize)
                .ToListAsync(cancellationToken);

            var dtos = _mapper.Map<IReadOnlyList<SuggestedFriendsDto>>(paged);

            // Populate mutual friends count
            var targetIds = dtos.Select(d => d.userId).ToList();
            var mutualCounts = await GetMutualFriendsCountsAsync(userId, targetIds, cancellationToken);
            foreach (var dto in dtos)
            {
                if (mutualCounts.TryGetValue(dto.userId, out var mCount))
                    dto.MutualFriends = mCount;
            }

            return Result.Success(new Pagination<SuggestedFriendsDto>(specParams.PageIndex, specParams.PageSize, count, dtos));
        }

        public async Task<Result> GetPendingFriendRequestsAsync(ClaimsPrincipal userPrincipal, PagingSpecParams specParams, CancellationToken cancellationToken = default)
        {
            var userId = userPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null)
                return Result.Failure(Error.Unauthorized);

            var spec = new PendingFriendRequestsSpecification(userId, specParams.PageIndex, specParams.PageSize);
            var countSpec = new PendingFriendRequestsCountSpecification(userId);

            var repo = _unitOfWork.GetRepository<Friend, int>();

            var pendingRequests = await repo.GetAllWithSpecAsync(spec, cancellationToken: cancellationToken);
            var totalCount = await repo.CountAsync(countSpec, cancellationToken);

            var mapped = _mapper.Map<IReadOnlyList<FriendsToReturnDto>>(pendingRequests, opt =>
            {
                opt.Items["CurrentUserId"] = userId;
            });

            // Populate mutual friends count
            var targetIds = mapped.Select(d => d.UserId).ToList();
            var mutualCounts = await GetMutualFriendsCountsAsync(userId, targetIds, cancellationToken);
            foreach (var dto in mapped)
            {
                if (mutualCounts.TryGetValue(dto.UserId, out var mCount))
                    dto.MutualFriends = mCount;
            }

            return Result.Success(new Pagination<FriendsToReturnDto>(specParams.PageIndex, specParams.PageSize, totalCount, mapped));
        }

        private async Task EnsureFollowingAsync(string followerId, string followingId, CancellationToken ct)
        {
            var existingFollow = await _unitOfWork.GetRepository<Follow, int>().GetByIdWithSpecAsync(new FollowByFollowerAndFollowingSpecification(followerId, followingId), ct);

            if (existingFollow != null)
            {
                if (existingFollow.Status == FollowStatus.Unfollowed)
                {
                    existingFollow.Status = FollowStatus.Following;
                    existingFollow.FollowedAt = DateTime.UtcNow;
                    await SendFollowNotification(followerId, followingId, ct);
                }
                return;
            }

            await _unitOfWork.GetRepository<Follow, int>().AddAsync(new Follow
            {
                FollowerId = followerId,
                FollowingId = followingId,
                Status = FollowStatus.Following,
                FollowedAt = DateTime.UtcNow
            }, ct);

            await SendFollowNotification(followerId, followingId, ct);
        }

        private async Task SendFollowNotification(string followerId, string followingId, CancellationToken ct)
        {
            // Get follower display name for the notification message
            var follower = await _userManager.FindByIdAsync(followerId);
            var actorName = follower?.DisplayName ?? _localizer["Common.Someone"];
            var message = _localizer["Friend.FollowNotification", actorName];

            await _notificationService.SendNotificationAsync(followingId, followerId, NotificationType.NewFollower, 0, message, ct);
        }

        private async Task RemoveFollowingAsync(string followerId, string followingId, CancellationToken ct)
        {
            var follow = await _unitOfWork.GetRepository<Follow, int>().GetByIdWithSpecAsync(new FollowByFollowerAndFollowingSpecification(followerId, followingId), ct);
            if (follow != null)
            {
                follow.Status = FollowStatus.Unfollowed;
            }
        }
        private async Task<Dictionary<string, int>> GetMutualFriendsCountsAsync(string currentUserId, IEnumerable<string> targetUserIds, CancellationToken ct)
        {
            var targetList = targetUserIds.ToList();
            if (string.IsNullOrEmpty(currentUserId) || !targetList.Any()) 
                return new Dictionary<string, int>();

            // 1. Get current user's friend IDs
            var myFriends = await _unitOfWork.GetRepository<Friend, int>().GetAllWithSpecAsync(new MyFriendIdsSpecification(currentUserId), cancellationToken: ct);
            var myFriendIds = myFriends.Select(f => f.RequesterId == currentUserId ? f.AddresseeId : f.RequesterId).ToList();

            if (!myFriendIds.Any()) 
                return targetList.ToDictionary(id => id, id => 0);

            // 2. Count friends in common for each target user
            var spec = new MutualFriendsSearchSpecification(myFriendIds, targetList);
            var mutualFriendships = await _unitOfWork.GetRepository<Friend, int>().GetAllWithSpecAsync(spec, cancellationToken: ct);

            return targetList.ToDictionary(
                id => id,
                id => mutualFriendships.Count(f => (f.RequesterId == id && myFriendIds.Contains(f.AddresseeId)) || 
                                                   (f.AddresseeId == id && myFriendIds.Contains(f.RequesterId)))
            );
        }
    }
}
