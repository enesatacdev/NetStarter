using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.RateLimiting;

namespace NetStarter.RateLimiting.Extensions;

public static class RateLimitingExtensions
{
    public static IServiceCollection AddNetStarterRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            // Global fixed window: 100 requests per minute
            options.AddFixedWindowLimiter("fixed", opt =>
            {
                opt.PermitLimit = int.Parse(configuration["RateLimiting:Fixed:PermitLimit"] ?? "100");
                opt.Window = TimeSpan.FromMinutes(1);
                opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                opt.QueueLimit = 5;
            });

            // Auth endpoints: sliding window 20 requests per minute
            options.AddSlidingWindowLimiter("sliding", opt =>
            {
                opt.PermitLimit = int.Parse(configuration["RateLimiting:Sliding:PermitLimit"] ?? "20");
                opt.Window = TimeSpan.FromMinutes(1);
                opt.SegmentsPerWindow = 4;
                opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                opt.QueueLimit = 3;
            });

            // Search endpoints: token bucket 50 requests per minute
            options.AddTokenBucketLimiter("token-bucket", opt =>
            {
                opt.TokenLimit = int.Parse(configuration["RateLimiting:TokenBucket:TokenLimit"] ?? "50");
                opt.ReplenishmentPeriod = TimeSpan.FromSeconds(10);
                opt.TokensPerPeriod = 10;
                opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                opt.QueueLimit = 5;
            });

            // SignalR concurrency limiter
            options.AddConcurrencyLimiter("concurrency", opt =>
            {
                opt.PermitLimit = int.Parse(configuration["RateLimiting:Concurrency:PermitLimit"] ?? "100");
                opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                opt.QueueLimit = 25;
            });

            // Per-IP policy
            options.AddPolicy("per-ip", context =>
            {
                var ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                return RateLimitPartition.GetFixedWindowLimiter(ipAddress, _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 60,
                    Window = TimeSpan.FromMinutes(1),
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    QueueLimit = 2
                });
            });

            options.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;

                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    context.HttpContext.Response.Headers.RetryAfter =
                        ((int)retryAfter.TotalSeconds).ToString();
                }

                await context.HttpContext.Response.WriteAsJsonAsync(new
                {
                    error = "Too many requests. Please try again later.",
                    retryAfterSeconds = context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retry)
                        ? (int)retry.TotalSeconds
                        : 60
                }, cancellationToken);
            };
        });

        return services;
    }

    public static WebApplication UseNetStarterRateLimiting(this WebApplication app)
    {
        app.UseRateLimiter();
        return app;
    }
}
