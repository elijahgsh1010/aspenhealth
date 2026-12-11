using Aspenhealth.Core.Settings;

namespace Aspenhealth.Application.Test.Settings;

public static class TestSettings
{
    public const string WithDefault = "Test.WithDefault";
    public const string NoDefault = "Test.NoDefault";
    public const string FromConfiguration = "Test.FromConfiguration";
    public const string ConfigurationAndGlobal = "Test.ConfigurationAndGlobal";
    public const string Updated = "Test.Updated";
    public const string Cleared = "Test.Cleared";
    public const string NullCleared = "Test.NullCleared";
    public const string Secret = "Test.Secret";
    public const string GlobalOnly = "Test.GlobalOnly";
    public const string Deleted = "Test.Deleted";
    public const string DeletedToo = "Test.DeletedToo";
    public const string ConfigOnly = "Test.ConfigOnly";
    public const string Stale = "Test.Stale";
    public const string RedisDown = "Test.RedisDown";
    public const string Refreshed = "Test.Refreshed";
}

public class TestSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        context.Add(
            new SettingDefinition(TestSettings.WithDefault, "default-value"),
            new SettingDefinition(TestSettings.NoDefault),
            new SettingDefinition(TestSettings.FromConfiguration, "default-value"),
            new SettingDefinition(TestSettings.ConfigurationAndGlobal, "default-value"),
            new SettingDefinition(TestSettings.Updated),
            new SettingDefinition(TestSettings.Cleared, "default-value"),
            new SettingDefinition(TestSettings.NullCleared),
            new SettingDefinition(TestSettings.Secret, isEncrypted: true),
            new SettingDefinition(TestSettings.GlobalOnly, "default-value").WithProviders(GlobalSettingValueProvider.ProviderName),
            new SettingDefinition(TestSettings.Deleted),
            new SettingDefinition(TestSettings.DeletedToo),
            new SettingDefinition(TestSettings.ConfigOnly).WithProviders(ConfigurationSettingValueProvider.ProviderName),
            new SettingDefinition(TestSettings.Stale),
            new SettingDefinition(TestSettings.RedisDown),
            new SettingDefinition(TestSettings.Refreshed));
    }
}
