using Proteus.Crypto;
using System.Security.Cryptography;

namespace Proteus.Lang.Types;

public enum Phase
{
    Handshake,
    Data
}

public static class PhaseExtensions
{
    public static Phase ParsePhase(string s) => s.ToUpperInvariant() switch
    {
        "HANDSHAKE" => Phase.Handshake,
        "DATA" => Phase.Data,
        _ => throw new FormatException($"Invalid phase: {s}")
    };
}

public enum PubkeyEncoding
{
    Raw,
    Der,
    Pem
}

public static class PubkeyEncodingExtensions
{
    public static PubkeyEncoding ParsePubkeyEncoding(string s) => s.ToUpperInvariant() switch
    {
        "RAW" => PubkeyEncoding.Raw,
        "DER" => PubkeyEncoding.Der,
        "PEM" => PubkeyEncoding.Pem,
        _ => throw new FormatException($"Invalid pubkey encoding: {s}")
    };

    public static int KeyLengthBytes(this PubkeyEncoding encoding) => encoding switch
    {
        PubkeyEncoding.Raw => 32,
        PubkeyEncoding.Der => 44,
        PubkeyEncoding.Pem => 115,
        _ => throw new ArgumentException("Invalid PubkeyEncoding")
    };
}

public abstract class FieldSemantic : IEquatable<FieldSemantic>, IComparable<FieldSemantic>
{
    public sealed class Payload : FieldSemantic
    {
        public override bool Equals(FieldSemantic? other) => other is Payload;
        public override int GetHashCode() => 1;
    }

    public sealed class Padding : FieldSemantic
    {
        public override bool Equals(FieldSemantic? other) => other is Padding;
        public override int GetHashCode() => 2;
    }

    public sealed class PaddingLength : FieldSemantic
    {
        public override bool Equals(FieldSemantic? other) => other is PaddingLength;
        public override int GetHashCode() => 3;
    }

    public sealed class Length : FieldSemantic
    {
        public override bool Equals(FieldSemantic? other) => other is Length;
        public override int GetHashCode() => 4;
    }

    public sealed class FixedString : FieldSemantic
    {
        public string Value { get; }
        public FixedString(string value) => Value = value;
        public override bool Equals(FieldSemantic? other) => other is FixedString fs && fs.Value == Value;
        public override int GetHashCode() => HashCode.Combine(5, Value);
    }

    public sealed class FixedBytes : FieldSemantic
    {
        public byte[] Value { get; }
        public FixedBytes(byte[] value) => Value = value;
        public override bool Equals(FieldSemantic? other) => other is FixedBytes fb && fb.Value.SequenceEqual(Value);
        public override int GetHashCode() => HashCode.Combine(6, Value);
    }

    public sealed class Random : FieldSemantic
    {
        public int Size { get; }
        public Random(int size) => Size = size;
        public override bool Equals(FieldSemantic? other) => other is Random r && r.Size == Size;
        public override int GetHashCode() => HashCode.Combine(7, Size);
    }

    public sealed class Pubkey : FieldSemantic
    {
        public PubkeyEncoding Encoding { get; }
        public Pubkey(PubkeyEncoding encoding) => Encoding = encoding;
        public override bool Equals(FieldSemantic? other) => other is Pubkey p && p.Encoding == Encoding;
        public override int GetHashCode() => HashCode.Combine(8, Encoding);
    }

    public abstract bool Equals(FieldSemantic? other);
    public override abstract int GetHashCode();
    public override bool Equals(object? obj) => obj is FieldSemantic other && Equals(other);

    public int CompareTo(FieldSemantic? other)
    {
        if (other is null) return 1;
        return GetHashCode().CompareTo(other.GetHashCode());
    }

    public static FieldSemantic Parse(string s) => s.ToUpperInvariant() switch
    {
        "PAYLOAD" => new Payload(),
        "PADDING" => new Padding(),
        "PADDING_LENGTH" => new PaddingLength(),
        "LENGTH" => new Length(),
        _ => throw new FormatException($"Invalid field semantic: {s}")
    };
}

public class SemanticBinding
{
    public Identifier Format { get; }
    public Identifier Field { get; }
    public FieldSemantic Semantic { get; }

    public SemanticBinding(Identifier format, Identifier field, FieldSemantic semantic)
    {
        Format = format ?? throw new ArgumentNullException(nameof(format));
        Field = field ?? throw new ArgumentNullException(nameof(field));
        Semantic = semantic ?? throw new ArgumentNullException(nameof(semantic));
    }
}

public class Semantics
{
    private readonly Dictionary<Identifier, FieldSemantic> _semantics;

    public Semantics(Dictionary<Identifier, FieldSemantic>? semantics = null)
    {
        _semantics = semantics ?? new Dictionary<Identifier, FieldSemantic>();
    }

    public Dictionary<Identifier, FieldSemantic> AsRef() => _semantics;
    public Dictionary<Identifier, FieldSemantic> AsMutRef() => _semantics;

    public Identifier? FindFieldId(FieldSemantic semantic)
    {
        return _semantics.FirstOrDefault(kvp => kvp.Value.Equals(semantic)).Key;
    }

    public List<(Identifier, byte[])> GetFixedFields()
    {
        var result = new List<(Identifier, byte[])>();

        foreach (var (id, semantic) in _semantics)
        {
            switch (semantic)
            {
                case FieldSemantic.FixedString fs:
                    result.Add((id, System.Text.Encoding.UTF8.GetBytes(fs.Value)));
                    break;

                case FieldSemantic.FixedBytes fb:
                    result.Add((id, fb.Value));
                    break;

                case FieldSemantic.Random r:
                    var bytes = new byte[r.Size];
                    RandomNumberGenerator.Fill(bytes);
                    result.Add((id, bytes));
                    break;

                case FieldSemantic.Pubkey p:
                    var key = new X25519PubKey();
                    var keyBytes = p.Encoding switch
                    {
                        PubkeyEncoding.Raw => key.AsBytes(),
                        PubkeyEncoding.Der => key.IntoDer(),
                        PubkeyEncoding.Pem => key.IntoPem(),
                        _ => throw new ArgumentException("Invalid PubkeyEncoding")
                    };
                    result.Add((id, keyBytes));
                    break;
            }
        }

        return result;
    }
}

public class AbstractFormatAndSemantics
{
    public AbstractFormat Format { get; }
    public Semantics Semantics { get; }

    public AbstractFormatAndSemantics(AbstractFormat format, Semantics? semantics = null)
    {
        Format = format ?? throw new ArgumentNullException(nameof(format));
        Semantics = semantics ?? new Semantics();
    }
}

public class SequenceSpecifier
{
    public Role Role { get; }
    public Phase Phase { get; }
    public Identifier Format { get; }

    public SequenceSpecifier(Role role, Phase phase, Identifier format)
    {
        Role = role;
        Phase = phase;
        Format = format ?? throw new ArgumentNullException(nameof(format));
    }
}

public class Password
{
    public string Value { get; }

    public Password(string value)
    {
        Value = value ?? throw new ArgumentNullException(nameof(value));
    }

    public static Password Parse(string s) => new(s);
}
