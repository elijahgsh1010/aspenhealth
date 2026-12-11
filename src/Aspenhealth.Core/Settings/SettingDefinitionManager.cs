using Aspenhealth.Core.Utility;
using System.Collections.Immutable;

namespace Aspenhealth.Core.Settings;

public class SettingDefinitionManager : ISettingDefinitionManager
{
    protected IStaticSettingDefinitionStore StaticStore { get; }
    protected IDynamicSettingDefinitionStore DynamicStore { get; }

    public SettingDefinitionManager(IStaticSettingDefinitionStore staticStore, IDynamicSettingDefinitionStore dynamicStore)
    {
        StaticStore = staticStore;
        DynamicStore = dynamicStore;
    }

    public virtual async Task<SettingDefinition> GetAsync(string name)
    {
        return await GetOrNullAsync(name)
               ?? throw new InvalidOperationException("Undefined setting: " + name);
    }

    public virtual async Task<SettingDefinition?> GetOrNullAsync(string name)
    {
        Check.NotNull(name, nameof(name));

        return await StaticStore.GetOrNullAsync(name) ?? await DynamicStore.GetOrNullAsync(name);
    }

    public virtual async Task<IReadOnlyList<SettingDefinition>> GetAllAsync()
    {
        var staticSettings = await StaticStore.GetAllAsync();
        var staticSettingNames = staticSettings
            .Select(p => p.Name)
            .ToImmutableHashSet();

        var dynamicSettings = await DynamicStore.GetAllAsync();

        return staticSettings.Concat(dynamicSettings.Where(d => !staticSettingNames.Contains(d.Name))).ToImmutableList();
    }
}
