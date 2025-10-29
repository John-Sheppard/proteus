namespace Proteus.Lang.Types;

public enum Cipher
{
    ChaCha20Poly1305,
    Aes128Gcm,
    Aes256Gcm
}

public static class CipherExtensions
{
    public static Cipher ParseCipher(string s) => s.ToUpperInvariant().Replace("-", "") switch
    {
        "CHACHA20POLY1305" => Cipher.ChaCha20Poly1305,
        "AES128GCM" => Cipher.Aes128Gcm,
        "AES256GCM" => Cipher.Aes256Gcm,
        _ => throw new FormatException($"Invalid cipher: {s}")
    };

    public static byte? BlockSizeBytes(this Cipher cipher) => cipher switch
    {
        Cipher.ChaCha20Poly1305 => null,
        Cipher.Aes128Gcm => 16,
        Cipher.Aes256Gcm => 16,
        _ => throw new ArgumentException("Invalid Cipher")
    };

    public static byte KeyLengthBytes(this Cipher cipher) => cipher switch
    {
        Cipher.Aes128Gcm => 16,
        Cipher.Aes256Gcm => 32,
        Cipher.ChaCha20Poly1305 => 32,
        _ => throw new ArgumentException("Invalid Cipher")
    };

    public static byte IvLengthBytes(this Cipher cipher) => cipher switch
    {
        Cipher.ChaCha20Poly1305 => 12,
        Cipher.Aes128Gcm => 12,
        Cipher.Aes256Gcm => 12,
        _ => throw new ArgumentException("Invalid Cipher")
    };

    public static byte MacTagBytes(this Cipher cipher) => cipher switch
    {
        Cipher.ChaCha20Poly1305 => 16,
        Cipher.Aes128Gcm => 16,
        Cipher.Aes256Gcm => 16,
        _ => throw new ArgumentException("Invalid Cipher")
    };
}

public class EncryptionFormatBinding : IEquatable<EncryptionFormatBinding>
{
    public Identifier ToFormatName { get; }
    public Identifier FromFormatName { get; }

    public EncryptionFormatBinding(Identifier toFormatName, Identifier fromFormatName)
    {
        ToFormatName = toFormatName ?? throw new ArgumentNullException(nameof(toFormatName));
        FromFormatName = fromFormatName ?? throw new ArgumentNullException(nameof(fromFormatName));
    }

    public bool Equals(EncryptionFormatBinding? other)
    {
        if (other is null) return false;
        return ToFormatName == other.ToFormatName && FromFormatName == other.FromFormatName;
    }

    public override bool Equals(object? obj) => obj is EncryptionFormatBinding other && Equals(other);

    public override int GetHashCode() => HashCode.Combine(ToFormatName, FromFormatName);
}

public class EncryptionFieldDirective
{
    public Identifier PtextName { get; }
    public Identifier CtextName { get; }
    public Identifier? MacName { get; }

    public EncryptionFieldDirective(Identifier ptextName, Identifier ctextName, Identifier? macName = null)
    {
        PtextName = ptextName ?? throw new ArgumentNullException(nameof(ptextName));
        CtextName = ctextName ?? throw new ArgumentNullException(nameof(ctextName));
        MacName = macName;
    }
}

public class EncryptionDirectives
{
    public EncryptionFormatBinding EncFmtBnd { get; }
    public List<EncryptionFieldDirective> EncFieldDirs { get; }

    public EncryptionDirectives(EncryptionFormatBinding encFmtBnd, List<EncryptionFieldDirective> encFieldDirs)
    {
        EncFmtBnd = encFmtBnd ?? throw new ArgumentNullException(nameof(encFmtBnd));
        EncFieldDirs = encFieldDirs ?? throw new ArgumentNullException(nameof(encFieldDirs));
    }
}

public class CryptoSpec
{
    public Password? Password { get; }
    public Cipher Cipher { get; }
    public Dictionary<EncryptionFormatBinding, EncryptionDirectives> Directives { get; }

    public CryptoSpec(Password? password, Cipher cipher, Dictionary<EncryptionFormatBinding, EncryptionDirectives>? directives = null)
    {
        Password = password;
        Cipher = cipher;
        Directives = directives ?? new Dictionary<EncryptionFormatBinding, EncryptionDirectives>();
    }

    public static CryptoSpec Create(Password? password, Cipher cipher, IEnumerable<EncryptionDirectives> directives)
    {
        var directivesDict = directives.ToDictionary(d => d.EncFmtBnd, d => d);
        return new CryptoSpec(password, cipher, directivesDict);
    }
}

public class Options
{
    public bool SeparateLengthFieldSetting { get; }

    public Options(bool separateLengthFieldSetting)
    {
        SeparateLengthFieldSetting = separateLengthFieldSetting;
    }
}

public class Psf
{
    public Dictionary<Identifier, AbstractFormatAndSemantics> Formats { get; }
    public List<SequenceSpecifier> Sequence { get; }
    public CryptoSpec? CryptoSpec { get; }
    public Options? Options { get; }

    public Psf(
        Dictionary<Identifier, AbstractFormatAndSemantics> formats,
        List<SequenceSpecifier> sequence,
        CryptoSpec? cryptoSpec = null,
        Options? options = null)
    {
        Formats = formats ?? throw new ArgumentNullException(nameof(formats));
        Sequence = sequence ?? throw new ArgumentNullException(nameof(sequence));
        CryptoSpec = cryptoSpec;
        Options = options;
    }

    private bool ValidateSeqs()
    {
        foreach (var s in Sequence)
        {
            if (!Formats.ContainsKey(s.Format))
                return false;
        }
        return true;
    }

    public bool IsValid() => ValidateSeqs();
}
