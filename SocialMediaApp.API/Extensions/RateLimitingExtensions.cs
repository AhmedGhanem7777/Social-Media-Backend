using SocialMediaApp.Application.Abstraction.Results.Errors;
using System.Security.Claims;
using System.Threading.RateLimiting;

namespace SocialMediaApp.API.Extensions
{
    public static class RateLimitingExtensions
    {
        public static IServiceCollection AddRateLimiting(this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                options.OnRejected = async (context, token) =>
                {
                    context.HttpContext.Response.ContentType = "application/json";

                    await context.HttpContext.Response.WriteAsJsonAsync(new Error("TooManyRequests", "You have exceeded the allowed number of requests. Please try again later.", ErrorType.TooManyRequests), token);
                };

                // AUTH POLICY (Sliding Window - Strict)
                options.AddPolicy("AuthPolicy", context =>
                    RateLimitPartition.GetSlidingWindowLimiter(
                        partitionKey: GetPartitionKey(context),
                        factory: _ => new SlidingWindowRateLimiterOptions
                        {
                            PermitLimit = 5,
                            Window = TimeSpan.FromMinutes(5),
                            SegmentsPerWindow = 5,
                            QueueLimit = 0,
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                        }));

                // AI POLICY (Sliding - Medium)
                options.AddPolicy("AIPolicy", context =>
                    RateLimitPartition.GetSlidingWindowLimiter(
                        partitionKey: GetPartitionKey(context),
                        factory: _ => new SlidingWindowRateLimiterOptions
                        {
                            PermitLimit = 30,
                            Window = TimeSpan.FromMinutes(1),
                            SegmentsPerWindow = 6,
                            QueueLimit = 2,
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                        }));

                // UPLOAD POLICY (Per User + Global Concurrency - Chained)
                options.AddPolicy("UploadPolicy", httpContext =>
                {
                    var userKey = GetPartitionKey(httpContext);

                    return RateLimitPartition.Get<string>(
                        userKey,
                        _ => RateLimiter.CreateChained(
                            new ConcurrencyLimiter(new ConcurrencyLimiterOptions
                            {
                                PermitLimit = 2,
                                QueueLimit = 2,
                                QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                            }),
                            new ConcurrencyLimiter(new ConcurrencyLimiterOptions
                            {
                                PermitLimit = 20,
                                QueueLimit = 10,
                                QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                            })
                        ));
                });

                // GENERAL API POLICY (Fast Fixed Window)
                options.AddPolicy("GeneralPolicy", context =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: GetPartitionKey(context),
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 150,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 5,
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                        }));
            });

            return services;
        }

        private static string GetPartitionKey(HttpContext context)
        {
            var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!string.IsNullOrWhiteSpace(userId))
                return $"user:{userId}";

            var ip = context.Request.Headers["X-Forwarded-For"].FirstOrDefault()?.Split(',')[0].Trim()
                     ?? context.Connection.RemoteIpAddress?.ToString()
                     ?? "unknown";

            return $"ip:{ip}";
        }
    }
}