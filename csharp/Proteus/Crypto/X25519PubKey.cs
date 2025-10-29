using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities.IO.Pem;
using System.Text;

namespace Proteus.Crypto;

public class X25519PubKey : IEquatable<X25519PubKey>
{
    private readonly byte[] _value;

    public X25519PubKey()
    {
        var keyPairGenerator = new X25519KeyPairGenerator();
        keyPairGenerator.Init(new X25519KeyGenerationParameters(new SecureRandom()));
        var keyPair = keyPairGenerator.GenerateKeyPair();
        var publicKey = (X25519PublicKeyParameters)keyPair.Public;
        _value = publicKey.GetEncoded();
    }

    private X25519PubKey(byte[] value)
    {
        if (value.Length != 32)
            throw new ArgumentException("X25519 public key must be 32 bytes", nameof(value));
        _value = (byte[])value.Clone();
    }

    public static X25519PubKey FromBytes(byte[] value)
    {
        if (value.Length != 32)
            throw new ArgumentException("X25519 public key must be 32 bytes");
        return new X25519PubKey(value);
    }

    public byte[] AsBytes() => (byte[])_value.Clone();

    public byte[] IntoDer()
    {
        var subjectPublicKeyInfo = new SubjectPublicKeyInfo(
            new AlgorithmIdentifier(new DerObjectIdentifier("1.3.101.110")),
            _value
        );
        return subjectPublicKeyInfo.GetDerEncoded();
    }

    public static X25519PubKey FromDer(byte[] value)
    {
        try
        {
            var spki = SubjectPublicKeyInfo.GetInstance(Asn1Object.FromByteArray(value));
            var keyBytes = spki.PublicKey.GetBytes();
            return FromBytes(keyBytes);
        }
        catch
        {
            throw new ArgumentException("Invalid DER encoding");
        }
    }

    public byte[] IntoPem()
    {
        var der = IntoDer();
        var pemObject = new PemObject("PUBLIC KEY", der);

        using var stringWriter = new StringWriter();
        var pemWriter = new Org.BouncyCastle.OpenSsl.PemWriter(stringWriter);
        pemWriter.WriteObject(pemObject);

        var pem = stringWriter.ToString().TrimEnd();
        var bytes = new List<byte>(Encoding.ASCII.GetBytes(pem));
        bytes.Add(0); // null terminator
        return bytes.ToArray();
    }

    public static X25519PubKey FromPem(byte[] value)
    {
        try
        {
            var pemString = Encoding.ASCII.GetString(value).TrimEnd('\0');
            using var stringReader = new StringReader(pemString);
            var pemReader = new Org.BouncyCastle.OpenSsl.PemReader(stringReader);
            var pemObject = pemReader.ReadPemObject();

            if (pemObject == null || pemObject.Type != "PUBLIC KEY")
                throw new ArgumentException("Invalid PEM format");

            return FromDer(pemObject.Content);
        }
        catch
        {
            throw new ArgumentException("Invalid PEM encoding");
        }
    }

    public byte[] ToArray() => AsBytes();

    public bool Equals(X25519PubKey? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return _value.SequenceEqual(other._value);
    }

    public override bool Equals(object? obj) => obj is X25519PubKey other && Equals(other);

    public override int GetHashCode()
    {
        unchecked
        {
            int hash = 17;
            foreach (var b in _value)
                hash = hash * 31 + b;
            return hash;
        }
    }

    public static bool operator ==(X25519PubKey? left, X25519PubKey? right)
    {
        if (left is null) return right is null;
        return left.Equals(right);
    }

    public static bool operator !=(X25519PubKey? left, X25519PubKey? right) => !(left == right);
}
