using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SocialMediaApp.Application.Abstraction.Contracts.Chat;
using SocialMediaApp.Application.Services.Chat;
using SocialMediaApp.Application.Abstraction.Contracts._Common;
using SocialMediaApp.Application.Abstraction.Contracts.Admin;
using SocialMediaApp.Application.Abstraction.Contracts.Comment;
using SocialMediaApp.Application.Abstraction.Contracts.FeedService;
using SocialMediaApp.Application.Abstraction.Contracts.Friend;
using SocialMediaApp.Application.Abstraction.Contracts.Hide;
using SocialMediaApp.Application.Abstraction.Contracts.Like;
using SocialMediaApp.Application.Abstraction.Contracts.Notification;
using SocialMediaApp.Application.Abstraction.Contracts.PostServices;
using SocialMediaApp.Application.Abstraction.Contracts.Reel;
using SocialMediaApp.Application.Abstraction.Contracts.Report;
using SocialMediaApp.Application.Abstraction.Contracts.Save;
using SocialMediaApp.Application.Abstraction.Contracts.Story;
using SocialMediaApp.Application.Abstraction.Contracts.User;
using SocialMediaApp.Application.Abstraction.Results.Errors;
using SocialMediaApp.Application.DTOs.Settings;
using SocialMediaApp.Application.Helpers;
using SocialMediaApp.Application.Mappings;
using SocialMediaApp.Application.Services._Common;
using SocialMediaApp.Application.Services.Admin;
using SocialMediaApp.Application.Services.Comments;
using SocialMediaApp.Application.Services.Feeds;
using SocialMediaApp.Application.Services.Friends;
using SocialMediaApp.Application.Services.Hide;
using SocialMediaApp.Application.Services.Likes;
using SocialMediaApp.Application.Services.Notifications;
using SocialMediaApp.Application.Services.Posts;
using SocialMediaApp.Application.Services.Reels;
using SocialMediaApp.Application.Services.Reports;
using SocialMediaApp.Application.Services.Save;
using SocialMediaApp.Application.Services.Stories;
using SocialMediaApp.Application.Services.Users;

namespace SocialMediaApp.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<MailSettings>(configuration.GetSection("MailSettings"));
            services.AddTransient(typeof(IMailService), typeof(MailService));

            services.AddScoped(typeof(IPostService), typeof(PostService));
            services.AddScoped(typeof(IFriendService), typeof(FriendService));
            services.AddScoped(typeof(IUserService), typeof(UserService));
            services.AddScoped(typeof(IEnumService), typeof(EnumService));
            services.AddScoped(typeof(IFeedService), typeof(FeedService));
            services.AddScoped(typeof(IStoryService), typeof(StoryService));
            services.AddScoped(typeof(IReelService), typeof(ReelService));
            services.AddScoped(typeof(ICommentService), typeof(CommentService));
            services.AddScoped(typeof(ILikeService), typeof(LikeService));
            services.AddScoped(typeof(IHideService), typeof(HideService));
            services.AddScoped(typeof(ISaveService), typeof(SaveService));
            services.AddScoped(typeof(IReportService), typeof(ReportService));
            services.AddScoped(typeof(INotificationService), typeof(NotificationService));
            services.AddScoped(typeof(IAdminService), typeof(AdminService));
            services.AddScoped(typeof(IChatService), typeof(ChatService));

            //services.AddAutoMapper(typeof(MappingProfiles));
            services.AddAutoMapper(cfg =>
            {
                cfg.AllowNullCollections = true;
                cfg.AllowNullDestinationValues = true;
            }, typeof(AssemblyReference).Assembly);
            services.AddScoped<LocalizedUserErrors>();
            return services;
        }
    }
}
