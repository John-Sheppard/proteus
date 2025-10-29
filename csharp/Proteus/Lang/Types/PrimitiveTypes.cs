namespace Proteus.Lang.Types;

public interface IStaticallySized
{
    int SizeOf();
}

public interface IMaybeSized
{
    int? MaybeSizeOf();
}

public interface INumericallyBounded
{
    (long Min, ulong Max) Bounds();
}

public enum BoolType
{
    True,
    False
}

public static class BoolTypeExtensions
{
    public static BoolType ParseBoolType(string s) => s.ToLowerInvariant() switch
    {
        "true" => BoolType.True,
        "false" => BoolType.False,
        _ => throw new FormatException($"Invalid bool: {s}")
    };

    public static bool ToBool(this BoolType boolType) => boolType switch
    {
        BoolType.True => true,
        BoolType.False => false,
        _ => throw new ArgumentException("Invalid BoolType")
    };
}

public enum NumericType
{
    U8,
    U16,
    U32,
    U64,
    I8,
    I16,
    I32,
    I64
}

public static class NumericTypeExtensions
{
    public static NumericType ParseNumericType(string s) => s.ToLowerInvariant() switch
    {
        "u8" => NumericType.U8,
        "u16" => NumericType.U16,
        "u32" => NumericType.U32,
        "u64" => NumericType.U64,
        "i8" => NumericType.I8,
        "i16" => NumericType.I16,
        "i32" => NumericType.I32,
        "i64" => NumericType.I64,
        _ => throw new FormatException($"Invalid numeric type: {s}")
    };

    public static (long Min, ulong Max) Bounds(this NumericType type) => type switch
    {
        NumericType.U8 => (byte.MinValue, byte.MaxValue),
        NumericType.U16 => (ushort.MinValue, ushort.MaxValue),
        NumericType.U32 => (uint.MinValue, uint.MaxValue),
        NumericType.U64 => (0, ulong.MaxValue),
        NumericType.I8 => (sbyte.MinValue, (ulong)sbyte.MaxValue),
        NumericType.I16 => (short.MinValue, (ulong)short.MaxValue),
        NumericType.I32 => (int.MinValue, (ulong)int.MaxValue),
        NumericType.I64 => (long.MinValue, (ulong)long.MaxValue),
        _ => throw new ArgumentException("Invalid NumericType")
    };

    public static int SizeOf(this NumericType type) => type switch
    {
        NumericType.U8 => sizeof(byte),
        NumericType.U16 => sizeof(ushort),
        NumericType.U32 => sizeof(uint),
        NumericType.U64 => sizeof(ulong),
        NumericType.I8 => sizeof(sbyte),
        NumericType.I16 => sizeof(short),
        NumericType.I32 => sizeof(int),
        NumericType.I64 => sizeof(long),
        _ => throw new ArgumentException("Invalid NumericType")
    };
}

public enum PrimitiveType
{
    NumericU8,
    NumericU16,
    NumericU32,
    NumericU64,
    NumericI8,
    NumericI16,
    NumericI32,
    NumericI64,
    Bool,
    Char
}

public static class PrimitiveTypeExtensions
{
    public static PrimitiveType FromNumeric(NumericType numeric) => numeric switch
    {
        NumericType.U8 => PrimitiveType.NumericU8,
        NumericType.U16 => PrimitiveType.NumericU16,
        NumericType.U32 => PrimitiveType.NumericU32,
        NumericType.U64 => PrimitiveType.NumericU64,
        NumericType.I8 => PrimitiveType.NumericI8,
        NumericType.I16 => PrimitiveType.NumericI16,
        NumericType.I32 => PrimitiveType.NumericI32,
        NumericType.I64 => PrimitiveType.NumericI64,
        _ => throw new ArgumentException("Invalid NumericType")
    };

    public static NumericType? ToNumeric(this PrimitiveType type) => type switch
    {
        PrimitiveType.NumericU8 => NumericType.U8,
        PrimitiveType.NumericU16 => NumericType.U16,
        PrimitiveType.NumericU32 => NumericType.U32,
        PrimitiveType.NumericU64 => NumericType.U64,
        PrimitiveType.NumericI8 => NumericType.I8,
        PrimitiveType.NumericI16 => NumericType.I16,
        PrimitiveType.NumericI32 => NumericType.I32,
        PrimitiveType.I64 => NumericType.I64,
        _ => null
    };

    public static int SizeOf(this PrimitiveType type) => type switch
    {
        PrimitiveType.NumericU8 => sizeof(byte),
        PrimitiveType.NumericU16 => sizeof(ushort),
        PrimitiveType.NumericU32 => sizeof(uint),
        PrimitiveType.NumericU64 => sizeof(ulong),
        PrimitiveType.NumericI8 => sizeof(sbyte),
        PrimitiveType.NumericI16 => sizeof(short),
        PrimitiveType.NumericI32 => sizeof(int),
        PrimitiveType.NumericI64 => sizeof(long),
        PrimitiveType.Bool => sizeof(bool),
        PrimitiveType.Char => sizeof(char),
        _ => throw new ArgumentException("Invalid PrimitiveType")
    };

    public static PrimitiveType ParsePrimitiveType(string s)
    {
        return s.ToLowerInvariant() switch
        {
            "bool" => PrimitiveType.Bool,
            "char" => PrimitiveType.Char,
            _ => FromNumeric(NumericTypeExtensions.ParseNumericType(s))
        };
    }
}

public enum CompoundType
{
    Message,
    MessageSpec
}

public enum DataType
{
    PrimitiveBool,
    PrimitiveChar,
    PrimitiveNumericU8,
    PrimitiveNumericU16,
    PrimitiveNumericU32,
    PrimitiveNumericU64,
    PrimitiveNumericI8,
    PrimitiveNumericI16,
    PrimitiveNumericI32,
    PrimitiveNumericI64,
    CompoundMessage,
    CompoundMessageSpec
}
