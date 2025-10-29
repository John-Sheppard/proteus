namespace Proteus.Lang.Types;

public enum UnaryOp
{
    SizeOf
}

public class UnaryOperation
{
    public UnaryOp Op { get; }
    public Identifier Identifier { get; }

    public UnaryOperation(UnaryOp op, Identifier identifier)
    {
        Op = op;
        Identifier = identifier ?? throw new ArgumentNullException(nameof(identifier));
    }
}

public record PrimitiveArray(PrimitiveType Type, int Length) : IStaticallySized, IMaybeSized
{
    public int SizeOf() => Type.SizeOf() * Length;
    public int? MaybeSizeOf() => SizeOf();

    public NumericType? TryToNumericType()
    {
        return Type.ToNumeric();
    }
}

public class DynamicArray : IMaybeSized
{
    public UnaryOperation Operation { get; }

    public DynamicArray(UnaryOperation operation)
    {
        Operation = operation ?? throw new ArgumentNullException(nameof(operation));
    }

    public Identifier? TryGetLengthField()
    {
        return Operation.Op == UnaryOp.SizeOf ? Operation.Identifier : null;
    }

    public int? MaybeSizeOf() => null;
}

public abstract class Array : IMaybeSized
{
    public abstract int? MaybeSizeOf();

    public static Array FromPrimitive(PrimitiveArray primitive) => new PrimitiveArrayWrapper(primitive);
    public static Array FromDynamic(DynamicArray dynamic) => new DynamicArrayWrapper(dynamic);

    public PrimitiveArray? AsPrimitive() => this is PrimitiveArrayWrapper p ? p.Inner : null;
    public DynamicArray? AsDynamic() => this is DynamicArrayWrapper d ? d.Inner : null;
}

internal class PrimitiveArrayWrapper : Array
{
    public PrimitiveArray Inner { get; }
    public PrimitiveArrayWrapper(PrimitiveArray inner) => Inner = inner;
    public override int? MaybeSizeOf() => Inner.MaybeSizeOf();
}

internal class DynamicArrayWrapper : Array
{
    public DynamicArray Inner { get; }
    public DynamicArrayWrapper(DynamicArray inner) => Inner = inner;
    public override int? MaybeSizeOf() => Inner.MaybeSizeOf();
}

public static class ArrayCorrespondence
{
    public static Array ForType<T>() where T : struct
    {
        if (typeof(T) == typeof(byte))
            return Array.FromPrimitive(new PrimitiveArray(PrimitiveType.NumericU8, 1));
        if (typeof(T) == typeof(ushort))
            return Array.FromPrimitive(new PrimitiveArray(PrimitiveType.NumericU16, 1));
        if (typeof(T) == typeof(uint))
            return Array.FromPrimitive(new PrimitiveArray(PrimitiveType.NumericU32, 1));
        if (typeof(T) == typeof(ulong))
            return Array.FromPrimitive(new PrimitiveArray(PrimitiveType.NumericU64, 1));
        if (typeof(T) == typeof(sbyte))
            return Array.FromPrimitive(new PrimitiveArray(PrimitiveType.NumericI8, 1));
        if (typeof(T) == typeof(short))
            return Array.FromPrimitive(new PrimitiveArray(PrimitiveType.NumericI16, 1));
        if (typeof(T) == typeof(int))
            return Array.FromPrimitive(new PrimitiveArray(PrimitiveType.NumericI32, 1));
        if (typeof(T) == typeof(long))
            return Array.FromPrimitive(new PrimitiveArray(PrimitiveType.NumericI64, 1));
        if (typeof(T) == typeof(bool))
            return Array.FromPrimitive(new PrimitiveArray(PrimitiveType.Bool, 1));
        if (typeof(T) == typeof(char))
            return Array.FromPrimitive(new PrimitiveArray(PrimitiveType.Char, 1));

        throw new NotSupportedException($"No array correspondence for type {typeof(T)}");
    }
}
