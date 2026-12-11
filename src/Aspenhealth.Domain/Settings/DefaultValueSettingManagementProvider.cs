#nullable enable
using Aspenhealth.Core.Settings;

namespace Aspenhealth.Domain.Settings;

public class DefaultValueSettingManagementProvider : ISettingManagementProvider
{
    public string Name => DefaultValueSettingValueProvider.ProviderName;

    public virtual Task<string?> GetOrNullAsync(SettingDefinition setting, string? providerKey)
    {
        return Task.FromResult(setting.DefaultValue);
    }

    public virtual Task SetAsync(SettingDefinition setting, string value, string? providerKey)
    {
        throw new InvalidOperationException(
            $"Can not set default value of a setting. It is only possible while defining the setting in a {nameof(ISettingDefinitionProvider)} implementation.");
    }

    public virtual Task ClearAsync(SettingDefinition setting, string? providerKey)
    {
        throw new InvalidOperationException(
            $"Can not clear default value of a setting. It is only possible while defining the setting in a {nameof(ISettingDefinitionProvider)} implementation.");
    }
}
