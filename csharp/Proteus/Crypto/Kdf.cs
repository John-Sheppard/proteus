using System.Security.Cryptography;
using System.Text;

namespace Proteus.Crypto;

public static class Kdf
{
    public static byte[] DeriveKey256(string password, string _salt)
    {
        // Simple SHA256-based key derivation (matching Rust implementation)
        using var sha256 = SHA256.Create();
        var passwordBytes = Encoding.UTF8.GetBytes(password);
        return sha256.ComputeHash(passwordBytes);
    }
}
