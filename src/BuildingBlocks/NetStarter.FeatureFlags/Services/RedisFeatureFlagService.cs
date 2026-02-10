using System.Collections.Concurrent;
using NetStarter.FeatureFlags.Interfaces;
using StackExchange.Redis;

namespace NetStarter.FeatureFlags.Services;

public class RedisFeatureFlagService : IFeatureFlagService
{
    private readonly IConnectionMultiplexer? _redis;
    private readonly ConcurrentDictionary<string, bool> _fallbackStore = new();
    private const string RedisKeyPrefix = "feature-flags:";

    public RedisFeatureFlagService(IConnectionMultiplexer? redis = null)
    {
        _redis = redis;
        InitializeDefaultFlags();
    }

    private void InitializeDefaultFlags()
    {
        var defaults = new Dictionary<string, bool>
        {
            ["enable-notifications"] = true,
            ["enable-elasticsearch-search"] = true,
            ["enable-rate-limiting"] = true,
            ["enable-order-events"] = true
        };

        foreach (var (key, value) in defaults)
        {
            _fallbackStore.TryAdd(key, value);
            if (_redis != null)
            {
                var db = _redis.GetDatabase();
                if (!db.KeyExists($"{RedisKeyPrefix}{key}"))
                {
                    db.StringSet($"{RedisKeyPrefix}{key}", value.ToString());
                }
            }
        }
    }

    public async Task<bool> IsEnabledAsync(string featureName)
    {
        if (_redis != null)
        {
            try
            {
                var db = _redis.GetDatabase();
                var value = await db.StringGetAsync($"{RedisKeyPrefix}{featureName}");
                if (value.HasValue)
                    return bool.Parse(value!);
            }
            catch
            {
                // Fallback to in-memory
            }
        }

        return _fallbackStore.GetValueOrDefault(featureName, false);
    }

    public async Task SetFeatureAsync(string featureName, bool enabled)
    {
        _fallbackStore[featureName] = enabled;

        if (_redis != null)
        {
            try
            {
                var db = _redis.GetDatabase();
                await db.StringSetAsync($"{RedisKeyPrefix}{featureName}", enabled.ToString());
            }
            catch
            {
                // In-memory already updated
            }
        }
    }

    public async Task<Dictionary<string, bool>> GetAllFeaturesAsync()
    {
        if (_redis != null)
        {
            try
            {
                var db = _redis.GetDatabase();
                var server = _redis.GetServers().FirstOrDefault();
                if (server != null)
                {
                    var keys = server.Keys(pattern: $"{RedisKeyPrefix}*").ToArray();
                    var result = new Dictionary<string, bool>();
                    foreach (var key in keys)
                    {
                        var featureName = key.ToString().Replace(RedisKeyPrefix, "");
                        var value = await db.StringGetAsync(key);
                        if (value.HasValue)
                            result[featureName] = bool.Parse(value!);
                    }
                    return result;
                }
            }
            catch
            {
                // Fallback
            }
        }

        return new Dictionary<string, bool>(_fallbackStore);
    }

    public async Task<bool> ToggleFeatureAsync(string featureName)
    {
        var current = await IsEnabledAsync(featureName);
        var newValue = !current;
        await SetFeatureAsync(featureName, newValue);
        return newValue;
    }
}
