using Aspenhealth.Core.Utility;
using Aspenhealth.Core.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Aspenhealth.Core.Settings;

public class SettingEncryptionService : ISettingEncryptionService
{
    protected IStringEncryptionService StringEncryptionService { get; }

    public ILogger<SettingEncryptionService> Logger { get; set; }

    public SettingEncryptionService(IStringEncryptionService stringEncryptionService)
    {
        StringEncryptionService = stringEncryptionService;
        Logger = NullLogger<SettingEncryptionService>.Instance;
    }

    public virtual string? Encrypt(SettingDefinition settingDefinition, string? plainValue)
    {
        if (plainValue.IsNullOrEmpty())
        {
            return plainValue;
        }

        return StringEncryptionService.Encrypt(plainValue);
    }

    public virtual string? Decrypt(SettingDefinition settingDefinition, string? encryptedValue)
    {
        if (encryptedValue.IsNullOrEmpty())
        {
            return encryptedValue;
        }

        try
        {
            return StringEncryptionService.Decrypt(encryptedValue);
        }
        catch (Exception e)
        {
            Logger.LogError(e, "Could not decrypt the value of setting {SettingName}", settingDefinition.Name);
            return string.Empty;
        }
    }
}
