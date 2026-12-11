using Aspenhealth.Core.Utility;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using StackExchange.Redis;

namespace Aspenhealth.Core.Caching;

public static class DistributedCachingServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="IDistributedCache{TCacheItem}"/>. The backing store is Redis when
    /// <c>Redis:Configuration</c> is set (optional <c>Redis:InstanceName</c> prefixes every key),
    /// otherwise an in-process memory cache, which is fine for a single instance and for tests.
    /// Redis errors are hidden by default (see <see cref="AbpDistributedCacheOptions.HideErrors"/>), so the app keeps
    /// working from the database when Redis is down.
    /// </summary>
    public static IServiceCollection AddDistributedCaching(this IServiceCollection services, IConfiguration configuration)
    {
        var redisConfiguration = configuration["Redis:Configuration"];

        if (!redisConfiguration.IsNullOrWhiteSpace())
        {
            services.AddStackExchangeRedisCache(options =>
            {
                var configurationOptions = ConfigurationOptions.Parse(redisConfiguration!);

                // StackExchange.Redis defaults abortConnect to true: while Redis is down every call retries the
                // connect and waits out connectTimeout before the error is hidden.
                if (!redisConfiguration!.Contains("abortConnect", StringComparison.OrdinalIgnoreCase))
                {
                    configurationOptions.AbortOnConnectFail = false;
                }

                // Without this, commands issued while disconnected wait in a queue until they time out.
                configurationOptions.BacklogPolicy = BacklogPolicy.FailFast;

                options.ConfigurationOptions = configurationOptions;
                options.InstanceName = configuration["Redis:InstanceName"];
            });
        }
        else
        {
            services.AddDistributedMemoryCache();
        }

        services.TryAddSingleton<IDistributedCacheSerializer, Utf8JsonDistributedCacheSerializer>();
        services.TryAddSingleton<IDistributedCacheKeyNormalizer, DistributedCacheKeyNormalizer>();
        services.TryAddTransient(typeof(IDistributedCache<>), typeof(DistributedCache<>));
        services.TryAddTransient(typeof(IDistributedCache<,>), typeof(DistributedCache<,>));

        return services;
    }
}
