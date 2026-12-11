using Aspenhealth.Core.Collections;

namespace Aspenhealth.Domain.Settings;

public class SettingManagementOptions
{
    /// <summary>Providers the <see cref="ISettingManager"/> reads and writes through, lowest precedence first.</summary>
    public ITypeList<ISettingManagementProvider> Providers { get; } = new TypeList<ISettingManagementProvider>();
}
