#nullable enable
using Aspenhealth.Core.Settings;

namespace Aspenhealth.Domain.Settings;

public class GlobalSettingManagementProvider : SettingManagementProvider
{
    public override string Name => GlobalSettingValueProvider.ProviderName;

    public GlobalSettingManagementProvider(ISettingManagementStore settingManagementStore)
        : base(settingManagementStore)
    {
    }

    protected override string? NormalizeProviderKey(string? providerKey)
    {
        return null;
    }
}
