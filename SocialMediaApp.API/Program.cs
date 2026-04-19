using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.OpenApi;
using SocialMediaApp.API.Extensions;
using SocialMediaApp.API.Hubs;
using SocialMediaApp.API.Middlewares;
using SocialMediaApp.Application;
using SocialMediaApp.Application.Abstraction.Contracts.Cache;
using SocialMediaApp.Application.Abstraction.Contracts.Chat;
using SocialMediaApp.Infrastructure;
using SocialMediaApp.Infrastructure.Services.MemoryCacheServices;
using Xabe.FFmpeg;
using Xabe.FFmpeg.Downloader;

namespace SocialMediaApp.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.EnableAnnotations();

                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter your JWT token"
                });

                options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                });
            });

            builder.Services.AddControllers();
            builder.Services.AddInfrastructureServices(builder.Configuration);
            builder.Services.AddIdentityServices(builder.Configuration);
            builder.Services.AddApplicationServices(builder.Configuration);
            builder.Services.AddRateLimiting();
            builder.Services.AddScoped<ActiveUserMiddleware>();

            // SignalR
            builder.Services.AddSignalR();
            builder.Services.AddScoped<IChatNotifier, ChatNotifier>();

            // Add Localization
            builder.Services.AddLocalizationService();

            // cors policy
            builder.Services.AddCors(CorsOptions =>
            {
                CorsOptions.AddPolicy("SocialMediaPolicy", policyOptions =>
                {
                    policyOptions.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin();
                });
            });

            // cache
            builder.Services.AddMemoryCache();
            builder.Services.AddScoped<ICacheService, MemoryCacheService>();

            var app = builder.Build();

            // Ensure FFmpeg binaries are available for thumbnail generation.
            var ffmpegDir = Path.Combine(app.Environment.ContentRootPath, ".ffmpeg");
            var ffmpegBinary = OperatingSystem.IsWindows()
                ? Path.Combine(ffmpegDir, "ffmpeg.exe")
                : Path.Combine(ffmpegDir, "ffmpeg");

            if (!File.Exists(ffmpegBinary))
            {
                Directory.CreateDirectory(ffmpegDir);
                try
                {
                    // Only attempt download if not present.
                    await FFmpegDownloader.GetLatestVersion(FFmpegVersion.Official, ffmpegDir);
                }
                catch
                {
                    // Non-blocking: upload still works even if thumbnail generation is unavailable.
                }
            }

            if (File.Exists(ffmpegBinary))
            {
                FFmpeg.SetExecutablesPath(ffmpegDir);
                Environment.SetEnvironmentVariable("FFMPEG_PATH", ffmpegBinary);
            }

            // Seed Roles
            using (var scope = app.Services.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                string[] roles = ["User", "Admin"];
                foreach (var role in roles)
                {
                    if (!await roleManager.RoleExistsAsync(role))
                        await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Enable localization middleware
            app.UseMiddleware<UserRequestLocalizationMiddleware>();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            else
            {
                // Configure the HTTP request pipeline.
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Social Media API v1");
                    c.RoutePrefix = string.Empty;
                });
            }

            var provider = new FileExtensionContentTypeProvider();
            provider.Mappings[".mkv"] = "video/x-matroska";
            provider.Mappings[".mov"] = "video/quicktime";
            provider.Mappings[".avi"] = "video/x-msvideo";
            provider.Mappings[".wmv"] = "video/x-ms-wmv";

            app.UseStaticFiles(new StaticFileOptions
            {
                ContentTypeProvider = provider
            });

            app.UseHttpsRedirection();

            app.UseCors("SocialMediaPolicy");

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseMiddleware<ActiveUserMiddleware>();

            app.UseRateLimiter();

            app.MapControllers();
            app.MapHub<ChatHub>("/hubs/chat");

            app.Run();
        }
    }
}
