using Microsoft.Extensions.Options;

namespace Aspenhealth.Core.Caching;

public class DistributedCacheKeyNormalizer : IDistributedCacheKeyNormalizer
{
    protected AbpDistributedCacheOptions DistributedCacheOptions { get; }

    public DistributedCacheKeyNormalizer(IOptions<AbpDistributedCacheOptions> distributedCacheOptions)
    {
        DistributedCacheOptions = distributedCacheOptions.Value;
    }

    public virtual string NormalizeKey(DistributedCacheKeyNormalizeArgs args)
    {
        return $"c:{args.CacheName},k:{DistributedCacheOptions.KeyPrefix}{args.Key}";
    }
}
