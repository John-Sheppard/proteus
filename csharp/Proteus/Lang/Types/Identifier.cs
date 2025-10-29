namespace Proteus.Lang.Types;

public sealed class Identifier : IEquatable<Identifier>, IComparable<Identifier>
{
    public string Value { get; }

    public Identifier(string value)
    {
        Value = value ?? throw new ArgumentNullException(nameof(value));
    }

    public static Identifier Parse(string s) => new(s);

    public bool Equals(Identifier? other) =>
        other is not null && Value == other.Value;

    public override bool Equals(object? obj) =>
        obj is Identifier other && Equals(other);

    public override int GetHashCode() => Value.GetHashCode();

    public int CompareTo(Identifier? other) =>
        other is null ? 1 : string.Compare(Value, other.Value, StringComparison.Ordinal);

    public override string ToString() => Value;

    public static bool operator ==(Identifier? left, Identifier? right)
    {
        if (left is null) return right is null;
        return left.Equals(right);
    }

    public static bool operator !=(Identifier? left, Identifier? right) => !(left == right);
}

public static class StringIdentifierExtensions
{
    public static Identifier ToId(this string s) => new(s);
}
