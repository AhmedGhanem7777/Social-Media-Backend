using AutoMapper;
using SocialMediaApp.Application.DTOs.Likes;
using SocialMediaApp.Application.DTOs.Admin;
using SocialMediaApp.Application.DTOs.Comment;
using SocialMediaApp.Application.DTOs.Feed;
using SocialMediaApp.Application.DTOs.Friend;
using SocialMediaApp.Application.DTOs.Hide;
using SocialMediaApp.Application.DTOs.Notification;
using SocialMediaApp.Application.DTOs.Post;
using SocialMediaApp.Application.DTOs.Reels;
using SocialMediaApp.Application.DTOs.Save;
using SocialMediaApp.Application.DTOs.Share;
using SocialMediaApp.Application.DTOs.Stories;
using SocialMediaApp.Application.DTOs.User;
using SocialMediaApp.Application.DTOs.Chat;
using SocialMediaApp.Core.Entities.Chat;
using SocialMediaApp.Core.Entities.Comments;
using SocialMediaApp.Core.Entities.Friends;
using SocialMediaApp.Core.Entities.HiddenItems;
using SocialMediaApp.Core.Entities.Identity;
using SocialMediaApp.Core.Entities.Notifications;
using SocialMediaApp.Core.Entities.Posts;
using SocialMediaApp.Core.Entities.Reels;
using SocialMediaApp.Core.Entities.Reports;
using SocialMediaApp.Core.Entities.SavedItems;
using SocialMediaApp.Core.Entities.Shares;
using SocialMediaApp.Core.Entities.Stories;
using SocialMediaApp.Core.Entities.StoryViews;
using SocialMediaApp.Core.Entities._Common.Enums;


namespace SocialMediaApp.Application.Mappings
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<Friend, FriendsToReturnDto>()
                .ForMember(d => d.DisplayName,
                    o => o.MapFrom((src, dest, destMember, context) =>
                        src.RequesterId == context.Items["CurrentUserId"].ToString()
                            ? src.Addressee.DisplayName
                            : src.Requester.DisplayName))
                .ForMember(d => d.ProfilePicture,
                    o => o.MapFrom((src, dest, destMember, context) =>
                        src.RequesterId == context.Items["CurrentUserId"].ToString()
                            ? src.Addressee.ProfilePicture
                            : src.Requester.ProfilePicture))
                .ForMember(d => d.Username,
                    o => o.MapFrom((src, dest, destMember, context) =>
                        src.RequesterId == context.Items["CurrentUserId"].ToString()
                            ? src.Addressee.UserName
                            : src.Requester.UserName))
                .ForMember(d => d.UserId,
                    o => o.MapFrom((src, dest, destMember, context) =>
                        src.RequesterId == context.Items["CurrentUserId"].ToString()
                            ? src.Addressee.Id
                            : src.Requester.Id));


            CreateMap<Address, AddressToReturnDto>();

            CreateMap<SocialLink, SocialLinkToReturnDto>()
                .ForMember(d => d.Platform, o => o.MapFrom(s => s.Platform.ToString()));

            CreateMap<ApplicationUser, LoggedUserResponseDto>()
                .ForMember(d => d.PostsCount, o => o.MapFrom(s => s.Posts.Count))
                .ForMember(d => d.FollowersCount, o => o.MapFrom(s => s.Followers.Count))
                .ForMember(d => d.FollowingCount, o => o.MapFrom(s => s.Following.Count));

            CreateMap<ApplicationUser, UserToReturnDto>()
                .ForMember(d => d.PostsCount, o => o.MapFrom(s => s.Posts.Count))
                .ForMember(d => d.FollowersCount, o => o.MapFrom(s => s.Followers.Count))
                .ForMember(d => d.FollowingCount, o => o.MapFrom(s => s.Following.Count));
            CreateMap<ApplicationUser, UserFollowDto>()
                .ForMember(d => d.UserId, o => o.MapFrom(s => s.Id));
            CreateMap<ApplicationUser, SearchUserDto>()
                .ForMember(d => d.UserId, o => o.MapFrom(s => s.Id));
            CreateMap<ApplicationUser, SuggestedFriendsDto>()
                .ForMember(d => d.userId, o => o.MapFrom(s => s.Id));
            CreateMap<ApplicationUser, AdminUserSummaryDto>();
            CreateMap<ApplicationUser, UserLikedDto>()
                .ForMember(d => d.UserId, o => o.MapFrom(s => s.Id));

            CreateMap<Post, PostFeedDto>()
                .ForMember(d => d.DisplayName, o => o.MapFrom(s => s.SharedFromPostId != null ? s.SharedFromPost.User.DisplayName : s.User.DisplayName))
                .ForMember(d => d.ProfilePicture, o => o.MapFrom(s => s.SharedFromPostId != null ? s.SharedFromPost.User.ProfilePicture : s.User.ProfilePicture))
                .ForMember(d => d.Content, o => o.MapFrom(s => s.SharedFromPostId != null ? s.SharedFromPost.Content : s.Content))
                .ForMember(d => d.ContentUrl, o => o.MapFrom(s => s.SharedFromPostId != null ? s.SharedFromPost.ContentUrl : s.ContentUrl))
                .ForMember(d => d.MediaKind, o => o.MapFrom(s => s.SharedFromPostId != null ? s.SharedFromPost.MediaKind : s.MediaKind))
                .ForMember(d => d.ThumbnailUrl, o => o.MapFrom(s => s.SharedFromPostId != null ? s.SharedFromPost.ThumbnailUrl : s.ThumbnailUrl))
                .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.SharedFromPostId != null ? s.SharedFromPost.CreatedAt : s.CreatedAt))
                .ForMember(d => d.UserId, o => o.MapFrom(s => s.SharedFromPostId != null ? s.SharedFromPost.UserId : s.UserId))
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.SharedFromPostId != null ? s.SharedFromPost.User.UserName : s.User.UserName))
                .ForMember(d => d.LikesCount, o => o.MapFrom(s => s.Likes.Count(l => l.Status == LikeStatus.Liked)))
                .ForMember(d => d.SharesCount, o => o.MapFrom(s => s.Reposts.Count))
                .ForMember(d => d.CommentsCount, o => o.MapFrom(s => s.Comments.Count))
                .ForMember(d => d.SavesCount, o => o.MapFrom(s => s.SavedByUsers.Count(su => su.Status == SaveStatus.Saved)))
                .ForMember(d => d.IsLikedByCurrentUser, o => o.MapFrom((src, dest, destMember, context) =>
                {
                    return src.Likes.Any(l => l.UserId == context.Items["CurrentUserId"].ToString() && l.Status == LikeStatus.Liked);
                }))
                .ForMember(d => d.ReactionType, o => o.MapFrom((src, dest, destMember, context) =>
                {
                    return src.Likes.FirstOrDefault(l => l.UserId == context.Items["CurrentUserId"].ToString() && l.Status == LikeStatus.Liked)?.Reaction.ToString();
                }))
                .ForMember(d => d.Reactions, o => o.MapFrom((src, dest, destMember, context) =>
                    src.Likes.Where(l => l.Status == LikeStatus.Liked)
                        .GroupBy(l => l.Reaction)
                        .Select(g => new ContentReactionSummaryDto
                        {
                            ReactionType = g.Key.ToString(),
                            Count = g.Count()
                        }).ToList()))
                .ForMember(d => d.IsViewedByCurrentUser, o => o.MapFrom((src, dest, destMember, context) =>
                    src.Views.Any(v => v.UserId == context.Items["CurrentUserId"].ToString())))
                .ForMember(d => d.IsFriend, o => o.MapFrom((src, dest, destMember, context) =>
                 {
                     var followingIds = (List<string>)context.Items["FollowingIds"];
                     return followingIds.Contains(src.UserId);
                 }))
                .ForMember(d => d.IsFollow, o => o.MapFrom((src, dest, destMember, context) =>
                 {
                     var followingIds = (List<string>)context.Items["FollowingIds"];
                     return followingIds.Contains(src.UserId);
                 }))
                .ForMember(d => d.IsShared, o => o.MapFrom(s => s.IsShared))
                .ForMember(d => d.SharedByUserId, o => o.MapFrom(s => s.SharedByUserId))
                .ForMember(d => d.SharedByDisplayName, o => o.MapFrom(s => s.SharedByUser != null ? s.SharedByUser.DisplayName : null))
                .ForMember(d => d.SharedByProfilePicture, o => o.MapFrom(s => s.SharedByUser != null ? s.SharedByUser.ProfilePicture : null))
                .ForMember(d => d.SharedAt, o => o.MapFrom(s => s.SharedFromPostId != null ? s.CreatedAt : (DateTime?)null))
                .ForMember(d => d.SharedCaption, o => o.MapFrom(s => s.SharedCaption))
                .ForMember(d => d.IsSavedByCurrentUser, o => o.MapFrom((src, dest, destMember, context) =>
                {
                    return src.SavedByUsers.Any(s => s.UserId == context.Items["CurrentUserId"].ToString() && s.Status == SaveStatus.Saved);
                }))
                .ForMember(d => d.HasUnseenStory, o => o.MapFrom((src, dest, destMember, context) =>
                    (src.SharedFromPostId != null ? src.SharedFromPost.User : src.User).Stories.Any(st => st.ExpiresAt > DateTime.UtcNow && !st.Views.Any(v => v.UserId == context.Items["CurrentUserId"].ToString()))));



            CreateMap<Reel, ReelFeedDto>()
                .ForMember(d => d.DisplayName, o => o.MapFrom(s => s.SharedFromReelId != null ? s.SharedFromReel.User.DisplayName : s.User.DisplayName))
                .ForMember(d => d.ProfilePicture, o => o.MapFrom(s => s.SharedFromReelId != null ? s.SharedFromReel.User.ProfilePicture : s.User.ProfilePicture))
                .ForMember(d => d.VideoUrl, o => o.MapFrom(s => s.SharedFromReelId != null ? s.SharedFromReel.VideoUrl : s.VideoUrl))
                .ForMember(d => d.ThumbnailUrl, o => o.MapFrom(s => s.SharedFromReelId != null ? s.SharedFromReel.ThumbnailUrl : s.ThumbnailUrl))
                .ForMember(d => d.Caption, o => o.MapFrom(s => s.SharedFromReelId != null ? s.SharedFromReel.Caption : s.Caption))
                .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.SharedFromReelId != null ? s.SharedFromReel.CreatedAt : s.CreatedAt))
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.SharedFromReelId != null ? s.SharedFromReel.User.UserName : s.User.UserName))
                .ForMember(d => d.LikesCount, o => o.MapFrom(s => s.Likes.Count(l => l.Status == LikeStatus.Liked)))
                .ForMember(d => d.CommentsCount, o => o.MapFrom(s => s.Comments.Count))
                .ForMember(d => d.SharesCount, o => o.MapFrom(s => s.Reposts.Count))
                .ForMember(d => d.SavesCount, o => o.MapFrom(s => s.SavedByUsers.Count(su => su.Status == SaveStatus.Saved)))
                .ForMember(d => d.IsLikedByCurrentUser, o => o.MapFrom((src, dest, destMember, context) =>
                {
                    return src.Likes.Any(l => l.UserId == context.Items["CurrentUserId"].ToString() && l.Status == LikeStatus.Liked);
                }))
                .ForMember(d => d.ReactionType, o => o.MapFrom((src, dest, destMember, context) =>
                {
                    return src.Likes.FirstOrDefault(l => l.UserId == context.Items["CurrentUserId"].ToString() && l.Status == LikeStatus.Liked)?.Reaction.ToString();
                }))
                .ForMember(d => d.Reactions, o => o.MapFrom((src, dest, destMember, context) =>
                    src.Likes.Where(l => l.Status == LikeStatus.Liked)
                        .GroupBy(l => l.Reaction)
                        .Select(g => new ContentReactionSummaryDto
                        {
                            ReactionType = g.Key.ToString(),
                            Count = g.Count()
                        }).ToList()))
                .ForMember(d => d.IsViewedByCurrentUser, o => o.MapFrom((src, dest, destMember, context) =>
                    src.Views.Any(v => v.UserId == context.Items["CurrentUserId"].ToString())))
                .ForMember(d => d.IsFriend, o => o.MapFrom((src, dest, destMember, context) =>
                {
                    var followingIds = (List<string>)context.Items["FollowingIds"];
                    return followingIds.Contains(src.UserId);
                }))
                .ForMember(d => d.IsFollow, o => o.MapFrom((src, dest, destMember, context) =>
                {
                    var followingIds = (List<string>)context.Items["FollowingIds"];
                    return followingIds.Contains(src.UserId);
                }))
                .ForMember(d => d.IsShared, o => o.MapFrom(s => s.IsShared))
                .ForMember(d => d.SharedByUserId, o => o.MapFrom(s => s.SharedByUserId))
                .ForMember(d => d.SharedByDisplayName, o => o.MapFrom(s => s.SharedByUser != null ? s.SharedByUser.DisplayName : null))
                .ForMember(d => d.SharedByProfilePicture, o => o.MapFrom(s => s.SharedByUser != null ? s.SharedByUser.ProfilePicture : null))
                .ForMember(d => d.SharedAt, o => o.MapFrom(s => s.SharedFromReelId != null ? s.CreatedAt : (DateTime?)null))
                .ForMember(d => d.SharedCaption, o => o.MapFrom(s => s.SharedCaption))
                .ForMember(d => d.IsSavedByCurrentUser, o => o.MapFrom((src, dest, destMember, context) =>
                {
                    return src.SavedByUsers.Any(s => s.UserId == context.Items["CurrentUserId"].ToString() && s.Status == SaveStatus.Saved);
                }))
                .ForMember(d => d.HasUnseenStory, o => o.MapFrom((src, dest, destMember, context) =>
                    (src.SharedFromReelId != null ? src.SharedFromReel.User : src.User).Stories.Any(st => st.ExpiresAt > DateTime.UtcNow && !st.Views.Any(v => v.UserId == context.Items["CurrentUserId"].ToString()))));


            
            CreateMap<Story, StoryFeedDto>()
                .ForMember(d => d.DisplayName, o => o.MapFrom(s => s.User.DisplayName))
                .ForMember(d => d.ProfilePicture, o => o.MapFrom(s => s.User.ProfilePicture))
                .ForMember(d => d.IsViewedByCurrentUser, o => o.MapFrom((src, dest, destMember, context) =>
                    src.Views.Any(v => v.UserId == context.Items["CurrentUserId"].ToString())))
                .ForMember(d => d.IsOwnStory, o => o.MapFrom((src, dest, destMember, context) =>
                    src.UserId == context.Items["CurrentUserId"].ToString()))
                .ForMember(d => d.HasUnseenStory, o => o.MapFrom((src, dest, destMember, context) =>
                    src.User.Stories.Any(st => st.ExpiresAt > DateTime.UtcNow && !st.Views.Any(v => v.UserId == context.Items["CurrentUserId"].ToString()))));
            
            CreateMap<Story, StoryToReturnDto>()
                .ForMember(d => d.DisplayName, o => o.MapFrom(s => s.User.DisplayName))
                .ForMember(d => d.ProfilePicture, o => o.MapFrom(s => s.User.ProfilePicture))
                .ForMember(d => d.IsViewedByCurrentUser, o => o.MapFrom((src, dest, destMember, context) =>
                    src.Views.Any(v => v.UserId == context.Items["CurrentUserId"].ToString())))
                .ForMember(d => d.IsOwnStory, o => o.MapFrom((src, dest, destMember, context) =>
                    src.UserId == context.Items["CurrentUserId"].ToString()))
                .ForMember(d => d.HasUnseenStory, o => o.MapFrom((src, dest, destMember, context) =>
                    src.User.Stories.Any(st => st.ExpiresAt > DateTime.UtcNow && !st.Views.Any(v => v.UserId == context.Items["CurrentUserId"].ToString()))))
                .ForMember(d => d.ViewsCount, o => o.MapFrom(s => s.Views.Count))
                .ForMember(d => d.Viewers, o => o.MapFrom(s => s.Views));

            CreateMap<StoryView, StoryViewerDto>()
                .ForMember(d => d.DisplayName, o => o.MapFrom(s => s.User.DisplayName))
                .ForMember(d => d.ProfilePicture, o => o.MapFrom(s => s.User.ProfilePicture));

            CreateMap<ApplicationUser, StoryUserDto>()
                .ForMember(d => d.UserId, o => o.MapFrom(s => s.Id))
                .ForMember(d => d.IsOwnStory, o => o.MapFrom((src, dest, destMember, context) =>
                    src.Id == context.Items["CurrentUserId"].ToString()))
                .ForMember(d => d.HasUnseenStory, o => o.MapFrom((src, dest, destMember, context) =>
                    src.Stories.Any(st => st.ExpiresAt > DateTime.UtcNow && !st.Views.Any(v => v.UserId == context.Items["CurrentUserId"].ToString()))));

            CreateMap<Post, PostDto>()
                .ForMember(d => d.DisplayName, o => o.MapFrom(s => s.SharedFromPostId != null ? s.SharedFromPost.User.DisplayName : s.User.DisplayName))
                .ForMember(d => d.ProfilePicture, o => o.MapFrom(s => s.SharedFromPostId != null ? s.SharedFromPost.User.ProfilePicture : s.User.ProfilePicture))
                .ForMember(d => d.Content, o => o.MapFrom(s => s.SharedFromPostId != null ? s.SharedFromPost.Content : s.Content))
                .ForMember(d => d.ContentUrl, o => o.MapFrom(s => s.SharedFromPostId != null ? s.SharedFromPost.ContentUrl : s.ContentUrl))
                .ForMember(d => d.MediaKind, o => o.MapFrom(s => s.SharedFromPostId != null ? s.SharedFromPost.MediaKind : s.MediaKind))
                .ForMember(d => d.ThumbnailUrl, o => o.MapFrom(s => s.SharedFromPostId != null ? s.SharedFromPost.ThumbnailUrl : s.ThumbnailUrl))
                .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.SharedFromPostId != null ? s.SharedFromPost.CreatedAt : s.CreatedAt))
                .ForMember(d => d.UserId, o => o.MapFrom(s => s.SharedFromPostId != null ? s.SharedFromPost.UserId : s.UserId))
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.SharedFromPostId != null ? s.SharedFromPost.User.UserName : s.User.UserName))
                .ForMember(d => d.LikesCount, o => o.MapFrom(s => s.Likes.Count(l => l.Status == LikeStatus.Liked)))
                .ForMember(d => d.SharesCount, o => o.MapFrom(s => s.Reposts.Count))
                .ForMember(d => d.CommentsCount, o => o.MapFrom(s => s.Comments.Count))
                .ForMember(d => d.SavesCount, o => o.MapFrom(s => s.SavedByUsers.Count(su => su.Status == SaveStatus.Saved)))
                .ForMember(d => d.IsLikedByCurrentUser, o => o.MapFrom((src, dest, destMember, context) =>
                {
                    return src.Likes.Any(l => l.UserId == context.Items["CurrentUserId"].ToString() && l.Status == LikeStatus.Liked);
                }))
                .ForMember(d => d.ReactionType, o => o.MapFrom((src, dest, destMember, context) =>
                {
                    return src.Likes.FirstOrDefault(l => l.UserId == context.Items["CurrentUserId"].ToString() && l.Status == LikeStatus.Liked)?.Reaction.ToString();
                }))
                .ForMember(d => d.Reactions, o => o.MapFrom((src, dest, destMember, context) =>
                    src.Likes.Where(l => l.Status == LikeStatus.Liked)
                        .GroupBy(l => l.Reaction)
                        .Select(g => new ContentReactionSummaryDto
                        {
                            ReactionType = g.Key.ToString(),
                            Count = g.Count()
                        }).ToList()))
                .ForMember(d => d.IsViewedByCurrentUser, o => o.MapFrom((src, dest, destMember, context) =>
                    src.Views.Any(v => v.UserId == context.Items["CurrentUserId"].ToString())))
                .ForMember(d => d.IsShared, o => o.MapFrom(s => s.IsShared))
                .ForMember(d => d.SharedByUserId, o => o.MapFrom(s => s.SharedByUserId))
                .ForMember(d => d.SharedByDisplayName, o => o.MapFrom(s => s.SharedByUser != null ? s.SharedByUser.DisplayName : null))
                .ForMember(d => d.SharedByProfilePicture, o => o.MapFrom(s => s.SharedByUser != null ? s.SharedByUser.ProfilePicture : null))
                .ForMember(d => d.SharedAt, o => o.MapFrom(s => s.SharedFromPostId != null ? s.CreatedAt : (DateTime?)null))
                .ForMember(d => d.SharedCaption, o => o.MapFrom(s => s.SharedCaption))
                .ForMember(d => d.IsSavedByCurrentUser, o => o.MapFrom((src, dest, destMember, context) =>
                {
                    return src.SavedByUsers.Any(s => s.UserId == context.Items["CurrentUserId"].ToString() && s.Status == SaveStatus.Saved);
                }))
                .ForMember(d => d.HasUnseenStory, o => o.MapFrom((src, dest, destMember, context) =>
                    (src.SharedFromPostId != null ? src.SharedFromPost.User : src.User).Stories.Any(st => st.ExpiresAt > DateTime.UtcNow && !st.Views.Any(v => v.UserId == context.Items["CurrentUserId"].ToString()))));


            CreateMap<Reel, ReelDto>()
                .ForMember(d => d.DisplayName, o => o.MapFrom(s => s.SharedFromReelId != null ? s.SharedFromReel.User.DisplayName : s.User.DisplayName))
                .ForMember(d => d.ProfilePicture, o => o.MapFrom(s => s.SharedFromReelId != null ? s.SharedFromReel.User.ProfilePicture : s.User.ProfilePicture))
                .ForMember(d => d.VideoUrl, o => o.MapFrom(s => s.SharedFromReelId != null ? s.SharedFromReel.VideoUrl : s.VideoUrl))
                .ForMember(d => d.ThumbnailUrl, o => o.MapFrom(s => s.SharedFromReelId != null ? s.SharedFromReel.ThumbnailUrl : s.ThumbnailUrl))
                .ForMember(d => d.Caption, o => o.MapFrom(s => s.SharedFromReelId != null ? s.SharedFromReel.Caption : s.Caption))
                .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.SharedFromReelId != null ? s.SharedFromReel.CreatedAt : s.CreatedAt))
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.SharedFromReelId != null ? s.SharedFromReel.User.UserName : s.User.UserName))
                .ForMember(d => d.LikesCount, o => o.MapFrom(s => s.Likes.Count(l => l.Status == LikeStatus.Liked)))
                .ForMember(d => d.CommentsCount, o => o.MapFrom(s => s.Comments.Count))
                .ForMember(d => d.SharesCount, o => o.MapFrom(s => s.Reposts.Count))
                .ForMember(d => d.SavesCount, o => o.MapFrom(s => s.SavedByUsers.Count(su => su.Status == SaveStatus.Saved)))
                .ForMember(d => d.IsLikedByCurrentUser, o => o.MapFrom((src, dest, destMember, context) =>
                {
                    return src.Likes.Any(l => l.UserId == context.Items["CurrentUserId"].ToString() && l.Status == LikeStatus.Liked);
                }))
                .ForMember(d => d.ReactionType, o => o.MapFrom((src, dest, destMember, context) =>
                {
                    return src.Likes.FirstOrDefault(l => l.UserId == context.Items["CurrentUserId"].ToString() && l.Status == LikeStatus.Liked)?.Reaction.ToString();
                }))
                .ForMember(d => d.Reactions, o => o.MapFrom((src, dest, destMember, context) =>
                    src.Likes.Where(l => l.Status == LikeStatus.Liked)
                        .GroupBy(l => l.Reaction)
                        .Select(g => new ContentReactionSummaryDto
                        {
                            ReactionType = g.Key.ToString(),
                            Count = g.Count()
                        }).ToList()))
                .ForMember(d => d.IsViewedByCurrentUser, o => o.MapFrom((src, dest, destMember, context) =>
                    src.Views.Any(v => v.UserId == context.Items["CurrentUserId"].ToString())))
                .ForMember(d => d.IsShared, o => o.MapFrom(s => s.IsShared))
                .ForMember(d => d.SharedByUserId, o => o.MapFrom(s => s.SharedByUserId))
                .ForMember(d => d.SharedByDisplayName, o => o.MapFrom(s => s.SharedByUser != null ? s.SharedByUser.DisplayName : null))
                .ForMember(d => d.SharedByProfilePicture, o => o.MapFrom(s => s.SharedByUser != null ? s.SharedByUser.ProfilePicture : null))
                .ForMember(d => d.SharedAt, o => o.MapFrom(s => s.SharedFromReelId != null ? s.CreatedAt : (DateTime?)null))
                .ForMember(d => d.SharedCaption, o => o.MapFrom(s => s.SharedCaption))
                .ForMember(d => d.IsSavedByCurrentUser, o => o.MapFrom((src, dest, destMember, context) =>
                {
                    return src.SavedByUsers.Any(s => s.UserId == context.Items["CurrentUserId"].ToString() && s.Status == SaveStatus.Saved);
                }))
                .ForMember(d => d.HasUnseenStory, o => o.MapFrom((src, dest, destMember, context) =>
                    (src.SharedFromReelId != null ? src.SharedFromReel.User : src.User).Stories.Any(st => st.ExpiresAt > DateTime.UtcNow && !st.Views.Any(v => v.UserId == context.Items["CurrentUserId"].ToString()))));




            CreateMap<Comment, CommentToReturnDto>()
                .ForMember(d => d.DisplayName, o => o.MapFrom(s => s.User.DisplayName))
                .ForMember(d => d.ProfilePicture, o => o.MapFrom(s => s.User.ProfilePicture))
                .ForMember(d => d.LikesCount, o => o.MapFrom(s => s.Likes.Count(l => l.Status == LikeStatus.Liked)))
                .ForMember(d => d.RepliesCount, o => o.MapFrom(s => s.Replies.Count))
                .ForMember(d => d.IsLikedByCurrentUser, o => o.MapFrom((src, dest, destMember, context) =>
                    src.Likes.Any(l => l.UserId == context.Items["CurrentUserId"].ToString() && l.Status == LikeStatus.Liked)))
                .ForMember(d => d.ReactionType, o => o.MapFrom((src, dest, destMember, context) =>
                {
                    return src.Likes.FirstOrDefault(l => l.UserId == context.Items["CurrentUserId"].ToString() && l.Status == LikeStatus.Liked)?.Reaction.ToString();
                }))
                .ForMember(d => d.Reactions, o => o.MapFrom((src, dest, destMember, context) =>
                    src.Likes.Where(l => l.Status == LikeStatus.Liked)
                        .GroupBy(l => l.Reaction)
                        .Select(g => new ContentReactionSummaryDto
                        {
                            ReactionType = g.Key.ToString(),
                            Count = g.Count()
                        }).ToList()));

            CreateMap<Comment, CommenterDto>()
                .ForMember(d => d.UserId, o => o.MapFrom(s => s.UserId))
                .ForMember(d => d.DisplayName, o => o.MapFrom(s => s.User.DisplayName))
                .ForMember(d => d.ProfilePicture, o => o.MapFrom(s => s.User.ProfilePicture));

            CreateMap<ApplicationUser, CommenterDto>()
                .ForMember(d => d.UserId, o => o.MapFrom(s => s.Id));

            CreateMap<SavedItem, SaveItemsToReturnDto>()
                .ForMember(d => d.Id, o => o.MapFrom(s => s.PostId ?? s.ReelId))
                .ForMember(d => d.ContentUrl, o => o.MapFrom(s =>
                    s.Post != null ? (s.Post.SharedFromPostId != null ? s.Post.SharedFromPost.ContentUrl : s.Post.ContentUrl) :
                    s.Reel != null ? (s.Reel.SharedFromReelId != null ? s.Reel.SharedFromReel.VideoUrl : s.Reel.VideoUrl) : null))
                .ForMember(d => d.LikesCount, o => o.MapFrom(s =>
                    s.Post != null ? s.Post.Likes.Count(l => l.Status == LikeStatus.Liked) :
                    s.Reel != null ? s.Reel.Likes.Count(l => l.Status == LikeStatus.Liked) : 0))
                .ForMember(d => d.Reactions, o => o.MapFrom((src, dest, destMember, context) =>
                {
                    var likes = src.Post != null ? src.Post.Likes : src.Reel != null ? src.Reel.Likes : null;
                    return likes?.Where(l => l.Status == LikeStatus.Liked)
                        .GroupBy(l => l.Reaction)
                        .Select(g => new ContentReactionSummaryDto
                        {
                            ReactionType = g.Key.ToString(),
                            Count = g.Count()
                        }).ToList() ?? new List<ContentReactionSummaryDto>();
                }))
                .ForMember(d => d.CreatedAt, o => o.MapFrom(s =>
                    s.Post != null ? (s.Post.SharedFromPostId != null ? s.Post.SharedFromPost.CreatedAt : s.Post.CreatedAt) :
                    s.Reel != null ? (s.Reel.SharedFromReelId != null ? s.Reel.SharedFromReel.CreatedAt : s.Reel.CreatedAt) : DateTime.MinValue))
                .ForMember(d => d.UserId, o => o.MapFrom(s =>
                    s.Post != null ? (s.Post.SharedFromPostId != null ? s.Post.SharedFromPost.UserId : s.Post.UserId) :
                    s.Reel != null ? (s.Reel.SharedFromReelId != null ? s.Reel.SharedFromReel.UserId : s.Reel.UserId) : null))
                .ForMember(d => d.DisplayName, o => o.MapFrom(s =>
                    s.Post != null ? (s.Post.SharedFromPostId != null ? s.Post.SharedFromPost.User.DisplayName : s.Post.User.DisplayName) :
                    s.Reel != null ? (s.Reel.SharedFromReelId != null ? s.Reel.SharedFromReel.User.DisplayName : s.Reel.User.DisplayName) : null))
                .ForMember(d => d.ProfilePicture, o => o.MapFrom(s =>
                    s.Post != null ? (s.Post.SharedFromPostId != null ? s.Post.SharedFromPost.User.ProfilePicture : s.Post.User.ProfilePicture) :
                    s.Reel != null ? (s.Reel.SharedFromReelId != null ? s.Reel.SharedFromReel.User.ProfilePicture : s.Reel.User.ProfilePicture) : null))
                .ForMember(d => d.ThumbnailUrl, o => o.MapFrom(s =>
                    s.Post != null ? (s.Post.SharedFromPostId != null ? s.Post.SharedFromPost.ThumbnailUrl : s.Post.ThumbnailUrl) :
                    s.Reel != null ? (s.Reel.SharedFromReelId != null ? s.Reel.SharedFromReel.ThumbnailUrl : s.Reel.ThumbnailUrl) : null))
                .ForMember(d => d.MediaKind, o => o.MapFrom(s =>
                    s.Post != null ? (s.Post.SharedFromPostId != null ? s.Post.SharedFromPost.MediaKind : s.Post.MediaKind) :
                    s.Reel != null ? MediaKind.Video : MediaKind.None))
                .ForMember(d => d.HasUnseenStory, o => o.MapFrom((src, dest, destMember, context) =>
                    src.Post != null ? (src.Post.SharedFromPostId != null ? src.Post.SharedFromPost.User.Stories.Any(st => st.ExpiresAt > DateTime.UtcNow && !st.Views.Any(v => v.UserId == context.Items["CurrentUserId"].ToString())) : src.Post.User.Stories.Any(st => st.ExpiresAt > DateTime.UtcNow && !st.Views.Any(v => v.UserId == context.Items["CurrentUserId"].ToString()))) :
                    src.Reel != null && (src.Reel.SharedFromReelId != null ? src.Reel.SharedFromReel.User.Stories.Any(st => st.ExpiresAt > DateTime.UtcNow && !st.Views.Any(v => v.UserId == context.Items["CurrentUserId"].ToString())) : src.Reel.User.Stories.Any(st => st.ExpiresAt > DateTime.UtcNow && !st.Views.Any(v => v.UserId == context.Items["CurrentUserId"].ToString())))));

            CreateMap<Notification, NotificationToReturnDto>()
                .ForMember(d => d.ActorName, o => o.MapFrom(s => s.Actor.DisplayName))
                .ForMember(d => d.Type, o => o.MapFrom(s => s.Type.ToString()))
                .ForMember(d => d.ActorProfilePicture, o => o.MapFrom(s => s.Actor.ProfilePicture));

            CreateMap<Report, AdminReportSummaryDto>()
                .ForMember(d => d.ReporterName, o => o.MapFrom(s => s.User.DisplayName))
                .ForMember(d => d.ReporterId, o => o.MapFrom(s => s.UserId))
                .ForMember(d => d.ReportedAt, o => o.MapFrom(s => s.CreatedAt))
                .ForMember(d => d.ContentOwnerId, o => o.MapFrom(s =>
                    s.Post != null ? s.Post.UserId : s.Reel != null ? s.Reel.UserId : null));

            CreateMap<HiddenItem, HiddenItemToReturnDto>();








            CreateMap<ItemShare, ShareToReturnDto>()
                .ForMember(d => d.DisplayName, o => o.MapFrom(s => s.User.DisplayName))
                .ForMember(d => d.ProfilePicture, o => o.MapFrom(s => s.User.ProfilePicture));

            CreateMap<ChatMessage, MessageDto>()
                .ForMember(d => d.MessageId, o => o.MapFrom(s => s.Id))
                .ForMember(d => d.SenderName, o => o.MapFrom(s => s.Sender.DisplayName))
                .ForMember(d => d.SenderAvatar, o => o.MapFrom(s => s.Sender.ProfilePicture))
                .ForMember(d => d.IsOwn, o => o.MapFrom((src, dest, destMember, context) => 
                    src.SenderId == context.Items["CurrentUserId"].ToString()))
                .ForMember(d => d.ParentContent, o => o.MapFrom(s => s.ReplyToMessage != null ? s.ReplyToMessage.Content : null))
                .ForMember(d => d.ParentSenderName, o => o.MapFrom(s => s.ReplyToMessage != null ? s.ReplyToMessage.Sender.DisplayName : null))
                .ForMember(d => d.Reactions, o => o.MapFrom((src, dest, destMember, context) => 
                    src.Reactions
                        .GroupBy(r => r.ReactionType)
                        .Select(g => new ReactionDto
                        {
                            ReactionType = g.Key.ToString(),
                            Count = g.Count(),
                            ReactedByMe = g.Any(r => r.UserId == context.Items["CurrentUserId"].ToString())
                        }).ToList()));
        }
    }
}
