namespace Aspenhealth.Core.Settings;

/// <summary>Read the effective value of settings (all providers, highest precedence wins).</summary>
public interface ISettingProvider
{
    Task<string?> GetOrNullAsync(string name);

    Task<List<SettingValue>> GetAllAsync(string[] names);

    Task<List<SettingValue>> GetAllAsync();
}
