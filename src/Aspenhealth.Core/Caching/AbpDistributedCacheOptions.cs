using Microsoft.Extensions.Caching.Distributed;

namespace Aspenhealth.Core.Caching;

public class AbpDistributedCacheOptions
{
    /// <summary>
    /// Throw or hide exceptions for the distributed cache. Default: true (a cache outage must not break the app).
    /// </summary>
    public bool HideErrors { get; set; } = true;

    /// <summary>Prefix added to every cache key.</summary>
    public string KeyPrefix { get; set; } = "";

    /// <summary>Entry options used when a cache has no specific configuration. Default: 20 minutes sliding expiration, as in ABP.</summary>
    public DistributedCacheEntryOptions GlobalCacheEntryOptions { get; set; } = new()
    {
        SlidingExpiration = TimeSpan.FromMinutes(20)
    };

    /// <summary>Cache specific entry options (func argument: name of the cache).</summary>
    public List<Func<string, DistributedCacheEntryOptions?>> CacheConfigurators { get; set; } = new();

    public void ConfigureCache<TCacheItem>(DistributedCacheEntryOptions? options)
    {
        ConfigureCache(typeof(TCacheItem), options);
    }

    public void ConfigureCache(Type cacheItemType, DistributedCacheEntryOptions? options)
    {
        ConfigureCache(CacheNameAttribute.GetCacheName(cacheItemType), options);
    }

    public void ConfigureCache(string cacheName, DistributedCacheEntryOptions? options)
    {
        CacheConfigurators.Add(name => cacheName != name ? null : options);
    }
}
