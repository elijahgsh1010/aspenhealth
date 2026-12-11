#nullable enable
namespace Aspenhealth.Domain.Settings;

public class SettingCacheItem
{
    private const string CacheKeyFormat = "pn:{0},pk:{1},n:{2}";

    public string? Value { get; set; }

    public SettingCacheItem()
    {
    }

    public SettingCacheItem(string? value)
    {
        Value = value;
    }

    public static string CalculateCacheKey(string name, string? providerName, string? providerKey)
    {
        return string.Format(CacheKeyFormat, providerName, providerKey, name);
    }
}
