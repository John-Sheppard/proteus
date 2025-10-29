using Proteus.Lang.Types;
using System.Buffers.Binary;

namespace Proteus.Lang;

public enum SetFieldError
{
    NotDefined,
    DowncastError,
    TypeError
}

public enum GetFieldError
{
    NotDefined,
    TypeError
}

public class Message
{
    private readonly ConcreteFormat _format;
    private readonly byte[] _data;

    public Message(ConcreteFormat format)
    {
        _format = format ?? throw new ArgumentNullException(nameof(format));
        var size = format.MaybeSizeOf() ?? throw new ArgumentException("Format must have concrete size");
        _data = new byte[size];

        // Initialize fixed fields
        foreach (var (fieldName, fieldValue) in format.FixedFields)
        {
            var slice = TryGetFieldSliceMut(fieldName);
            if (slice != null)
            {
                Array.Copy(fieldValue, 0, _data, slice.Value.Offset, Math.Min(fieldValue.Length, slice.Value.Size));
            }
        }
    }

    private (int Offset, int Size)? GetFieldSlice(Identifier fieldName)
    {
        var result = _format.Format.TryGetFieldTypeOffsetAndSize(fieldName);
        if (result == null) return null;
        var (_, offset, size) = result.Value;
        return (offset, size);
    }

    private (int Offset, int Size)? TryGetFieldSliceMut(Identifier fieldName) => GetFieldSlice(fieldName);

    public void SetFieldUnsignedNumeric(Identifier fieldName, UInt128 value)
    {
        var result = _format.Format.TryGetFieldTypeOffsetAndSize(fieldName);
        if (result == null)
            throw new InvalidOperationException("Field not defined");

        var (dtype, offset, size) = result.Value;
        var primitiveArray = dtype.AsPrimitive();

        if (primitiveArray == null || primitiveArray.Length > 1)
            throw new InvalidOperationException("Type error");

        var numericType = primitiveArray.TryToNumericType();
        if (numericType == null)
            throw new InvalidOperationException("Type error");

        var span = _data.AsSpan(offset, size);

        switch (numericType.Value)
        {
            case NumericType.U8:
                if (value > byte.MaxValue) throw new OverflowException("Downcast error");
                span[0] = (byte)value;
                break;
            case NumericType.U16:
                if (value > ushort.MaxValue) throw new OverflowException("Downcast error");
                BinaryPrimitives.WriteUInt16LittleEndian(span, (ushort)value);
                break;
            case NumericType.U32:
                if (value > uint.MaxValue) throw new OverflowException("Downcast error");
                BinaryPrimitives.WriteUInt32LittleEndian(span, (uint)value);
                break;
            case NumericType.U64:
                if (value > ulong.MaxValue) throw new OverflowException("Downcast error");
                BinaryPrimitives.WriteUInt64LittleEndian(span, (ulong)value);
                break;
            default:
                throw new InvalidOperationException("Type error");
        }
    }

    public UInt128 GetFieldUnsignedNumeric(Identifier fieldName)
    {
        var result = _format.Format.TryGetFieldTypeOffsetAndSize(fieldName);
        if (result == null)
            throw new InvalidOperationException("Field not defined");

        var (dtype, offset, size) = result.Value;
        var primitiveArray = dtype.AsPrimitive();

        if (primitiveArray == null || primitiveArray.Length > 1)
            throw new InvalidOperationException("Type error");

        var numericType = primitiveArray.TryToNumericType();
        if (numericType == null)
            throw new InvalidOperationException("Type error");

        var span = _data.AsSpan(offset, size);

        return numericType.Value switch
        {
            NumericType.U8 => span[0],
            NumericType.U16 => BinaryPrimitives.ReadUInt16LittleEndian(span),
            NumericType.U32 => BinaryPrimitives.ReadUInt32LittleEndian(span),
            NumericType.U64 => BinaryPrimitives.ReadUInt64LittleEndian(span),
            _ => throw new InvalidOperationException("Type error")
        };
    }

    public void SetLengthField()
    {
        int nbytes = 0;
        foreach (var field in _format.Format.Fields)
        {
            if (field.Name.Value == "payload")
            {
                nbytes = field.MaybeSizeOf() ?? 0;
            }
        }

        SetFieldUnsignedNumeric(new Identifier("length"), (UInt128)nbytes);
    }

    public int LenSuffix(Identifier fieldName)
    {
        int nbytes = 0;
        bool doSum = false;

        foreach (var field in _format.Format.Fields)
        {
            if (doSum)
            {
                nbytes += field.MaybeSizeOf() ?? 0;
            }
            else if (field.Name == fieldName)
            {
                doSum = true;
            }
        }

        return nbytes;
    }

    public byte[] GetFieldBytes(Identifier fieldName)
    {
        var slice = GetFieldSlice(fieldName);
        if (slice == null)
            throw new InvalidOperationException("Field not defined");

        var result = new byte[slice.Value.Size];
        Array.Copy(_data, slice.Value.Offset, result, 0, slice.Value.Size);
        return result;
    }

    public void SetFieldBytes(Identifier fieldName, byte[] bytes)
    {
        var slice = GetFieldSlice(fieldName);
        if (slice == null)
            throw new InvalidOperationException("Field not defined");

        if (slice.Value.Size != bytes.Length)
            throw new ArgumentException("Size mismatch");

        Array.Copy(bytes, 0, _data, slice.Value.Offset, bytes.Length);
    }

    public byte[] IntoInner() => (byte[])_data.Clone();

    public byte[]? IntoInnerField(Identifier fieldName)
    {
        var result = _format.Format.TryGetFieldTypeOffsetAndSize(fieldName);
        if (result == null) return null;

        var (_, offset, size) = result.Value;
        var fieldData = new byte[size];
        Array.Copy(_data, offset, fieldData, 0, size);
        return fieldData;
    }
}
