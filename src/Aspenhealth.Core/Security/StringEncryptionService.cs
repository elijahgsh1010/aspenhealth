using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace Aspenhealth.Core.Security;

public class StringEncryptionService : IStringEncryptionService
{
    private const int Iterations = 1000;

    protected AbpStringEncryptionOptions Options { get; }

    public StringEncryptionService(IOptions<AbpStringEncryptionOptions> options)
    {
        Options = options.Value;
    }

    public virtual string? Encrypt(string? plainText, string? passPhrase = null, byte[]? salt = null)
    {
        if (plainText == null)
        {
            return null;
        }

        var plainTextBytes = Encoding.UTF8.GetBytes(plainText);
        using var password = CreateKeyDerivation(passPhrase, salt);
        var keyBytes = password.GetBytes(Options.Keysize / 8);

        using var symmetricKey = Aes.Create();
        symmetricKey.Mode = CipherMode.CBC;
        using var encryptor = symmetricKey.CreateEncryptor(keyBytes, Options.InitVectorBytes);
        using var memoryStream = new MemoryStream();
        using (var cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
        {
            cryptoStream.Write(plainTextBytes, 0, plainTextBytes.Length);
            cryptoStream.FlushFinalBlock();
        }

        return Convert.ToBase64String(memoryStream.ToArray());
    }

    public virtual string? Decrypt(string? cipherText, string? passPhrase = null, byte[]? salt = null)
    {
        if (string.IsNullOrEmpty(cipherText))
        {
            return null;
        }

        var cipherTextBytes = Convert.FromBase64String(cipherText);
        using var password = CreateKeyDerivation(passPhrase, salt);
        var keyBytes = password.GetBytes(Options.Keysize / 8);

        using var symmetricKey = Aes.Create();
        symmetricKey.Mode = CipherMode.CBC;
        using var decryptor = symmetricKey.CreateDecryptor(keyBytes, Options.InitVectorBytes);
        using var memoryStream = new MemoryStream(cipherTextBytes);
        using var cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read);
        using var output = new MemoryStream();
        cryptoStream.CopyTo(output);

        return Encoding.UTF8.GetString(output.ToArray());
    }

    private Rfc2898DeriveBytes CreateKeyDerivation(string? passPhrase, byte[]? salt)
    {
        return new Rfc2898DeriveBytes(
            passPhrase ?? Options.DefaultPassPhrase,
            salt ?? Options.DefaultSalt,
            Iterations,
            HashAlgorithmName.SHA1);
    }
}
