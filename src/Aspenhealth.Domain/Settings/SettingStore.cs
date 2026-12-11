#nullable enable
using Aspenhealth.Core.Settings;

namespace Aspenhealth.Domain.Settings;

public class SettingStore : ISettingStore
{
    protected ISettingManagementStore ManagementStore { get; }

    public SettingStore(ISettingManagementStore managementStore)
    {
        ManagementStore = managementStore;
    }

    public virtual Task<string?> GetOrNullAsync(string name, string? providerName, string? providerKey)
    {
        return ManagementStore.GetOrNullAsync(name, providerName, providerKey);
    }

    public virtual Task<List<SettingValue>> GetAllAsync(string[] names, string? providerName, string? providerKey)
    {
        return ManagementStore.GetListAsync(names, providerName, providerKey);
    }
}
