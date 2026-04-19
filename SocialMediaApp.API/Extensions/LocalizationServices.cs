using Microsoft.AspNetCore.Localization;
using SocialMediaApp.API.Middlewares;
using System.Globalization;

namespace SocialMediaApp.API.Extensions
{
    public static class LocalizationServices
    {
        public static IServiceCollection AddLocalizationService(this IServiceCollection services)
        {
            // Add Localization
            services.AddLocalization(options =>
            {
                options.ResourcesPath = "";
            });

            // Register localization middleware
            services.AddScoped<UserRequestLocalizationMiddleware>();

            // Configure supported cultures
            var supportedCultures = new[]
            {
                new CultureInfo("en"),
                new CultureInfo("ar")
            };

            services.Configure<RequestLocalizationOptions>(options =>
            {
                options.DefaultRequestCulture = new RequestCulture("en");
                options.SupportedCultures = supportedCultures;
                options.SupportedUICultures = supportedCultures;
            });

            return services;
        }
    }
}
