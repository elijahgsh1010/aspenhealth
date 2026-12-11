namespace Aspenhealth.Core.Settings;

/// <summary>
/// Derive from this class and register it in <see cref="AbpSettingOptions.DefinitionProviders"/>
/// to define the settings of a module or application.
/// </summary>
public abstract class SettingDefinitionProvider : ISettingDefinitionProvider
{
    public abstract void Define(ISettingDefinitionContext context);
}
