using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Aspenhealth.Core.Settings;

public class SettingValueProviderManager : ISettingValueProviderManager
{
    public List<ISettingValueProvider> Providers => _lazyProviders.Value;

    protected AbpSettingOptions Options { get; }

    private readonly Lazy<List<ISettingValueProvider>> _lazyProviders;

    public SettingValueProviderManager(IServiceProvider serviceProvider, IOptions<AbpSettingOptions> options)
    {
        Options = options.Value;

        _lazyProviders = new Lazy<List<ISettingValueProvider>>(
            () => Options
                .ValueProviders
                .Select(type => (ISettingValueProvider)serviceProvider.GetRequiredService(type))
                .ToList(),
            true);
    }
}
