#nullable enable
using Aspenhealth.Core.Settings;

namespace Aspenhealth.Domain.Settings;

public abstract class SettingManagementProvider : ISettingManagementProvider
{
    public abstract string Name { get; }

    protected ISettingManagementStore SettingManagementStore { get; }

    protected SettingManagementProvider(ISettingManagementStore settingManagementStore)
    {
        SettingManagementStore = settingManagementStore;
    }

    public virtual Task<string?> GetOrNullAsync(SettingDefinition setting, string? providerKey)
    {
        return SettingManagementStore.GetOrNullAsync(setting.Name, Name, NormalizeProviderKey(providerKey));
    }

    public virtual Task SetAsync(SettingDefinition setting, string value, string? providerKey)
    {
        return SettingManagementStore.SetAsync(setting.Name, value, Name, NormalizeProviderKey(providerKey));
    }

    public virtual Task ClearAsync(SettingDefinition setting, string? providerKey)
    {
        return SettingManagementStore.DeleteAsync(setting.Name, Name, NormalizeProviderKey(providerKey));
    }

    protected virtual string? NormalizeProviderKey(string? providerKey)
    {
        return providerKey;
    }
}
