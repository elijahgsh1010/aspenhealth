namespace Aspenhealth.Core.Security;

/// <summary>
/// Can be used to simply encrypt/decrypt texts.
/// Use <see cref="AbpStringEncryptionOptions"/> to configure default values.
/// </summary>
public interface IStringEncryptionService
{
    string? Encrypt(string? plainText, string? passPhrase = null, byte[]? salt = null);

    string? Decrypt(string? cipherText, string? passPhrase = null, byte[]? salt = null);
}
