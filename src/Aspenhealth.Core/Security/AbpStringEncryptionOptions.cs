using System.Text;

namespace Aspenhealth.Core.Security;

/// <summary>
/// Options used by <see cref="IStringEncryptionService"/>.
/// The defaults are ABP's well-known public defaults: override them (pass phrase, salt, IV) in real deployments.
/// </summary>
public class AbpStringEncryptionOptions
{
    /// <summary>Key size of the encryption algorithm. Default: 256.</summary>
    public int Keysize { get; set; } = 256;

    /// <summary>Default password to encrypt/decrypt texts. Set this to another value for security.</summary>
    public string DefaultPassPhrase { get; set; } = "gsKnGZ041HLL4IM8";

    /// <summary>Initialization vector. Must be 16 bytes for AES.</summary>
    public byte[] InitVectorBytes { get; set; } = Encoding.ASCII.GetBytes("jkE49230Tf093b42");

    /// <summary>Salt for the key derivation function.</summary>
    public byte[] DefaultSalt { get; set; } = Encoding.ASCII.GetBytes("hgt!16kl");
}
