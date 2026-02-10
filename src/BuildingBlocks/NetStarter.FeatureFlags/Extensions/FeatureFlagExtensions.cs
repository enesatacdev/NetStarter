using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NetStarter.FeatureFlags.Interfaces;
using NetStarter.FeatureFlags.Services;
using StackExchange.Redis;

namespace NetStarter.FeatureFlags.Extensions;

public static class FeatureFlagExtensions
{
    public static IServiceCollection AddFeatureFlags(this IServiceCollection services, IConfiguration configuration)
    {
        var redisConnectionString = configuration.GetConnectionString("Redis") ?? configuration["Redis:ConnectionString"];

        if (!string.IsNullOrEmpty(redisConnectionString))
        {
            try
            {
                var redis = ConnectionMultiplexer.Connect(redisConnectionString);
                services.AddSingleton<IConnectionMultiplexer>(redis);
                services.AddSingleton<IFeatureFlagService>(sp =>
                    new RedisFeatureFlagService(sp.GetService<IConnectionMultiplexer>()));
            }
            catch
            {
                // If Redis unavailable, use in-memory fallback
                services.AddSingleton<IFeatureFlagService>(new RedisFeatureFlagService());
            }
        }
        else
        {
            services.AddSingleton<IFeatureFlagService>(new RedisFeatureFlagService());
        }

        return services;
    }
}
