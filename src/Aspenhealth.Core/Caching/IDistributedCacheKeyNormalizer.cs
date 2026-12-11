namespace Aspenhealth.Core.Caching;

public interface IDistributedCacheKeyNormalizer
{
    string NormalizeKey(DistributedCacheKeyNormalizeArgs args);
}

public class DistributedCacheKeyNormalizeArgs
{
    public string Key { get; }

    public string CacheName { get; }

    public DistributedCacheKeyNormalizeArgs(string key, string cacheName)
    {
        Key = key;
        CacheName = cacheName;
    }
}
