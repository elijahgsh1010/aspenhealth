namespace Aspenhealth.Core.Settings;

public interface IDynamicSettingDefinitionStore
{
    Task<SettingDefinition> GetAsync(string name);

    Task<IReadOnlyList<SettingDefinition>> GetAllAsync();

    Task<SettingDefinition?> GetOrNullAsync(string name);
}
