using Aspenhealth.Core.Collections;

namespace Aspenhealth.Core.Settings;

public class AbpSettingOptions
{
    /// <summary>Classes that declare the settings (<see cref="ISettingDefinitionProvider"/>).</summary>
    public ITypeList<ISettingDefinitionProvider> DefinitionProviders { get; } = new TypeList<ISettingDefinitionProvider>();

    /// <summary>
    /// Where values come from, in precedence order: later providers win over earlier ones.
    /// </summary>
    public ITypeList<ISettingValueProvider> ValueProviders { get; } = new TypeList<ISettingValueProvider>();
}
