#nullable enable
using Aspenhealth.Core.Settings;

namespace Aspenhealth.Domain.Settings;

/// <summary>Reads and writes saved setting values (read and write side of the setting table).</summary>
public interface ISettingManagementStore
{
    Task<string?> GetOrNullAsync(string name, string? providerName, string? providerKey);

    Task<List<SettingValue>> GetListAsync(string? providerName, string? providerKey);

    Task<List<SettingValue>> GetListAsync(string[] names, string? providerName, string? providerKey);

    Task SetAsync(string name, string value, string? providerName, string? providerKey);

    Task DeleteAsync(string name, string? providerName, string? providerKey);
}
