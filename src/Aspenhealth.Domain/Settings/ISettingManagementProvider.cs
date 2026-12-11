#nullable enable
using Aspenhealth.Core.Settings;

namespace Aspenhealth.Domain.Settings;

public interface ISettingManagementProvider
{
    string Name { get; }

    Task<string?> GetOrNullAsync(SettingDefinition setting, string? providerKey);

    Task SetAsync(SettingDefinition setting, string value, string? providerKey);

    Task ClearAsync(SettingDefinition setting, string? providerKey);
}
