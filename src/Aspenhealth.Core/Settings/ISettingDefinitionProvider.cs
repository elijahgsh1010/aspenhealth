namespace Aspenhealth.Core.Settings;

public interface ISettingDefinitionProvider
{
    void Define(ISettingDefinitionContext context);
}
