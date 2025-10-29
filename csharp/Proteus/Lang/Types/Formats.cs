namespace Proteus.Lang.Types;

public class Field : IMaybeSized
{
    public Identifier Name { get; }
    public Array DType { get; }

    public Field(Identifier name, Array dtype)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        DType = dtype ?? throw new ArgumentNullException(nameof(dtype));
    }

    public int? MaybeSizeOf() => DType.MaybeSizeOf();
}

public class Format : IMaybeSized
{
    public Identifier Name { get; }
    public List<Field> Fields { get; }

    public Format(Identifier name, List<Field> fields)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Fields = fields ?? throw new ArgumentNullException(nameof(fields));
    }

    public (Array DType, int Offset, int Size)? TryGetFieldTypeOffsetAndSize(Identifier fieldName)
    {
        int acc = 0;
        foreach (var field in Fields)
        {
            var size = field.DType.MaybeSizeOf();
            if (size == null) return null;

            if (field.Name == fieldName)
                return (field.DType, acc, size.Value);

            acc += size.Value;
        }
        return null;
    }

    public Field? TryGetFieldByName(Identifier fieldName)
    {
        return Fields.FirstOrDefault(f => f.Name == fieldName);
    }

    public int FixedFieldsSize()
    {
        return Fields.Sum(f => f.MaybeSizeOf() ?? 0);
    }

    public (Format Prefix, Format Suffix) SplitIntoFixedSizedPrefixDynamicSuffix()
    {
        var fixedFields = new List<Field>();
        var dynamicFields = new List<Field>();
        bool inPrefix = true;

        foreach (var field in Fields)
        {
            if (inPrefix && field.MaybeSizeOf().HasValue)
            {
                fixedFields.Add(field);
            }
            else
            {
                dynamicFields.Add(field);
                inPrefix = false;
            }
        }

        return (
            new Format(new Identifier(Name.Value + "_prefix"), fixedFields),
            new Format(new Identifier(Name.Value + "_suffix"), dynamicFields)
        );
    }

    public (Format Prefix, Format Suffix) SplitIntoDynamicPrefixAndFixedSuffix()
    {
        var dynamicFields = new List<Field>();
        var fixedFields = new List<Field>();
        bool inPrefix = true;

        foreach (var field in Fields)
        {
            if (inPrefix && !field.MaybeSizeOf().HasValue)
            {
                dynamicFields.Add(field);
            }
            else
            {
                fixedFields.Add(field);
                inPrefix = false;
            }
        }

        return (
            new Format(new Identifier(Name.Value + "_prefix"), dynamicFields),
            new Format(new Identifier(Name.Value + "_suffix"), fixedFields)
        );
    }

    public int? MaybeSizeOf()
    {
        int total = 0;
        foreach (var field in Fields)
        {
            var size = field.MaybeSizeOf();
            if (!size.HasValue) return null;
            total += size.Value;
        }
        return total;
    }
}

public class AbstractFormat : IMaybeSized
{
    public Format Format { get; }
    public List<(Identifier, byte[])> FixedFields { get; }

    public AbstractFormat(Format format, List<(Identifier, byte[])>? fixedFields = null)
    {
        Format = format ?? throw new ArgumentNullException(nameof(format));
        FixedFields = fixedFields ?? new List<(Identifier, byte[])>();
    }

    public List<Identifier> GetDynamicArrays()
    {
        return Format.Fields
            .Where(f => !f.MaybeSizeOf().HasValue)
            .Select(f => f.Name)
            .ToList();
    }

    public ConcreteFormat Concretize(List<(Identifier, int)> sizes)
    {
        var newFormat = new Format(Format.Name, new List<Field>(Format.Fields));

        foreach (var (id, size) in sizes)
        {
            for (int i = 0; i < newFormat.Fields.Count; i++)
            {
                var field = newFormat.Fields[i];
                if (field.Name == id && field.DType.AsDynamic() != null)
                {
                    newFormat.Fields[i] = new Field(
                        field.Name,
                        Array.FromPrimitive(new PrimitiveArray(PrimitiveType.NumericU8, size))
                    );
                }
            }
        }

        return new ConcreteFormat(newFormat, FixedFields);
    }

    public Format IntoInner() => Format;
    public int? MaybeSizeOf() => Format.MaybeSizeOf();
}

public class ConcreteFormat : IStaticallySized, IMaybeSized
{
    public Format Format { get; }
    public List<(Identifier, byte[])> FixedFields { get; }

    public ConcreteFormat(Format format, List<(Identifier, byte[])>? fixedFields = null)
    {
        Format = format ?? throw new ArgumentNullException(nameof(format));
        FixedFields = fixedFields ?? new List<(Identifier, byte[])>();

        if (!format.MaybeSizeOf().HasValue)
            throw new ArgumentException("Format must have a concrete size", nameof(format));
    }

    public Format IntoInner() => Format;
    public int SizeOf() => Format.MaybeSizeOf()!.Value;
    public int? MaybeSizeOf() => SizeOf();
}
