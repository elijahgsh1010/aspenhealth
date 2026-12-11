using Aspenhealth.Core.Security;
using Aspenhealth.Core.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Aspenhealth.Domain.Settings;

public static class SettingServiceCollectionExtensions
{
    /// <summary>
    /// Registers setting definitions, value providers, the database-backed <see cref="ISettingStore"/>,
    /// <see cref="ISettingProvider"/> (read) and <see cref="ISettingManager"/> (read/write).
    /// Needs the repositories, the unit of work and <c>AddDistributedCaching</c> to be registered too.
    /// </summary>
    public static IServiceCollection AddSettings(this IServiceCollection services)
    {
        services.AddSingleton<IStaticSettingDefinitionStore, StaticSettingDefinitionStore>();
        services.AddSingleton<IDynamicSettingDefinitionStore, NullDynamicSettingDefinitionStore>();
        services.AddSingleton<ISettingDefinitionManager, SettingDefinitionManager>();

        services.AddTransient<AspenhealthSettingDefinitionProvider>();

        services.AddScoped<ISettingValueProviderManager, SettingValueProviderManager>();
        services.AddTransient<DefaultValueSettingValueProvider>();
        services.AddTransient<ConfigurationSettingValueProvider>();
        services.AddTransient<GlobalSettingValueProvider>();

        services.AddTransient<DefaultValueSettingManagementProvider>();
        services.AddTransient<ConfigurationSettingManagementProvider>();
        services.AddTransient<GlobalSettingManagementProvider>();

        services.AddTransient<IStringEncryptionService, StringEncryptionService>();
        services.AddTransient<ISettingEncryptionService, SettingEncryptionService>();
        services.AddTransient<ISettingManagementStore, SettingManagementStore>();
        services.AddTransient<ISettingStore, SettingStore>();
        services.AddTransient<ISettingProvider, SettingProvider>();
        services.AddTransient<ISettingManager, SettingManager>();

        services.Configure<AbpSettingOptions>(options =>
        {
            options.DefinitionProviders.Add<AspenhealthSettingDefinitionProvider>();

            options.ValueProviders.Add<DefaultValueSettingValueProvider>();
            options.ValueProviders.Add<ConfigurationSettingValueProvider>();
            options.ValueProviders.Add<GlobalSettingValueProvider>();
        });

        services.Configure<SettingManagementOptions>(options =>
        {
            options.Providers.Add<DefaultValueSettingManagementProvider>();
            options.Providers.Add<ConfigurationSettingManagementProvider>();
            options.Providers.Add<GlobalSettingManagementProvider>();
        });

        return services;
    }

    /// <summary>
    /// Makes the value providers read the setting table directly (<see cref="DbSettingStore"/>) instead of
    /// through the cache. Call after <see cref="AddSettings"/>.
    /// </summary>
    public static IServiceCollection AddDbSettingStore(this IServiceCollection services)
    {
        return services.Replace(ServiceDescriptor.Transient<ISettingStore, DbSettingStore>());
    }
}
