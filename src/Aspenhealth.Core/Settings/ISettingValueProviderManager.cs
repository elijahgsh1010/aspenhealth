namespace Aspenhealth.Core.Settings;

public interface ISettingValueProviderManager
{
    List<ISettingValueProvider> Providers { get; }
}
