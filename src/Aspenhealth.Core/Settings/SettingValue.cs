using Aspenhealth.Core.Utility;
namespace Aspenhealth.Core.Settings;

[Serializable]
public class SettingValue : NameValue<string?>
{
    public SettingValue()
    {
    }

    public SettingValue(string name, string? value)
    {
        Name = name;
        Value = value;
    }
}
