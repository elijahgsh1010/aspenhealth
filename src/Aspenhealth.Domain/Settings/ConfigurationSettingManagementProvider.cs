#nullable enable
using Aspenhealth.Core.Settings;
using Microsoft.Extensions.Configuration;

namespace Aspenhealth.Domain.Settings;

public class ConfigurationSettingManagementProvider : ISettingManagementProvider
{
    public string Name => ConfigurationSettingValueProvider.ProviderName;

    protected IConfiguration Configuration { get; }

    public ConfigurationSettingManagementProvider(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public virtual Task<string?> GetOrNullAsync(SettingDefinition setting, string? providerKey)
    {
        return Task.FromResult(Configuration[ConfigurationSettingValueProvider.ConfigurationNamePrefix + setting.Name]);
    }

    public virtual Task SetAsync(SettingDefinition setting, string value, string? providerKey)
    {
        throw new InvalidOperationException("Can not set a setting value to the application configuration.");
    }

    public virtual Task ClearAsync(SettingDefinition setting, string? providerKey)
    {
        throw new InvalidOperationException("Can not clear a setting value from the application configuration.");
    }
}
