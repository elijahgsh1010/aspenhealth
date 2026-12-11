namespace Aspenhealth.Core.Settings;

/// <summary>
/// Read side of the saved setting values.
/// </summary>
public interface ISettingStore
{
    Task<string?> GetOrNullAsync(string name, string? providerName, string? providerKey);

    Task<List<SettingValue>> GetAllAsync(string[] names, string? providerName, string? providerKey);
}
