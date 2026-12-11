#nullable enable
using Aspenhealth.Core.Settings;

namespace Aspenhealth.Domain.Settings;

public class AspenhealthSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        context.Add(
            new SettingDefinition(AspenhealthSettings.GstRate, "0.09"),
            new SettingDefinition(AspenhealthSettings.ConsultationFee, "22"));
    }
}
