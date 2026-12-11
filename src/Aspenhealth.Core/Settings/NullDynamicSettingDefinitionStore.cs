using System.Collections.Immutable;

namespace Aspenhealth.Core.Settings;

public class NullDynamicSettingDefinitionStore : IDynamicSettingDefinitionStore
{
    private static readonly Task<SettingDefinition?> CachedNullableSettingResult = Task.FromResult((SettingDefinition?)null);

    private static readonly Task<IReadOnlyList<SettingDefinition>> CachedSettingsResult =
        Task.FromResult((IReadOnlyList<SettingDefinition>)ImmutableList<SettingDefinition>.Empty);

    public Task<SettingDefinition> GetAsync(string name)
    {
        throw new InvalidOperationException("Undefined setting: " + name);
    }

    public Task<IReadOnlyList<SettingDefinition>> GetAllAsync()
    {
        return CachedSettingsResult;
    }

    public Task<SettingDefinition?> GetOrNullAsync(string name)
    {
        return CachedNullableSettingResult;
    }
}
