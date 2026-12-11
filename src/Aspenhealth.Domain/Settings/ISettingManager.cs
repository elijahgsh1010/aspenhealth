#nullable enable
using Aspenhealth.Core.Settings;

namespace Aspenhealth.Domain.Settings;

/// <summary>Read and change setting values for a given provider (e.g. global).</summary>
public interface ISettingManager
{
    Task<string?> GetOrNullAsync(string name, string? providerName, string? providerKey, bool fallback = true);

    Task<List<SettingValue>> GetAllAsync(string providerName, string? providerKey, bool fallback = true);

    /// <summary>Saves a value. A null value clears it.</summary>
    Task SetAsync(string name, string? value, string providerName, string? providerKey, bool forceToSet = false);

    Task DeleteAsync(string providerName, string? providerKey);
}
