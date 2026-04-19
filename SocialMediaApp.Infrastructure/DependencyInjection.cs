using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SocialMediaApp.Application.Abstraction.Contracts.AuthServices;
using SocialMediaApp.Application.Abstraction.Contracts.Chat;
using SocialMediaApp.Application.Abstraction.Contracts.FileService;
using SocialMediaApp.Application.Abstraction.Contracts.LoggedInUserService;
using SocialMediaApp.Application.Abstraction.Contracts.Translation;
using SocialMediaApp.Core.Contracts.UnitOfWork;
using SocialMediaApp.Infrastructure.Persistence._Data;
using SocialMediaApp.Infrastructure.Persistence._Data.Interceptors;
using SocialMediaApp.Infrastructure.Persistence.UnitOfWork;
using SocialMediaApp.Infrastructure.Services.AuthServices;
using SocialMediaApp.Infrastructure.Services.Chat;
using SocialMediaApp.Infrastructure.Services.FileService;
using SocialMediaApp.Infrastructure.Services.LoggedInUserService;
using SocialMediaApp.Infrastructure.Services.Translation;

namespace SocialMediaApp.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<SocialMediaDbContext>((serviceProvider, options) =>
            {
                options
                .UseLazyLoadingProxies()
                .UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
                .AddInterceptors(serviceProvider.GetRequiredService<AuditInterceptor>());
            });


            services.AddHttpContextAccessor();
            services.AddScoped(typeof(AuditInterceptor));
            services.AddScoped<ILoggedInUserService, LoggedInUserService>();

            services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork));
            services.AddScoped<IAuthService, AuthService>();
            services.AddTransient(typeof(IFileService), typeof(FileService));


            services.AddHttpClient<ITranslationService, LibreTranslateService>();

            services.AddMemoryCache();
            services.AddSingleton<IOnlineTracker, OnlineTracker>();

            return services;
        }
    }
}
