using Proteus.Lang.Types;

namespace Proteus.Lang;

public enum DataKind
{
    Bytes,
    Format,
    Message,
    Number
}

public abstract class Data
{
    public abstract DataKind Kind { get; }

    public sealed class BytesData : Data
    {
        public byte[] Value { get; }
        public BytesData(byte[] value) => Value = value;
        public override DataKind Kind => DataKind.Bytes;
    }

    public sealed class FormatData : Data
    {
        public ConcreteFormat Value { get; }
        public FormatData(ConcreteFormat value) => Value = value;
        public override DataKind Kind => DataKind.Format;
    }

    public sealed class MessageData : Data
    {
        public Message Value { get; }
        public MessageData(Message value) => Value = value;
        public override DataKind Kind => DataKind.Message;
    }

    public sealed class NumberData : Data
    {
        public UInt128 Value { get; }
        public NumberData(UInt128 value) => Value = value;
        public override DataKind Kind => DataKind.Number;
    }

    // Factory methods
    public static Data From(byte[] bytes) => new BytesData(bytes);
    public static Data From(ConcreteFormat format) => new FormatData(format);
    public static Data From(Message message) => new MessageData(message);
    public static Data From(UInt128 number) => new NumberData(number);

    // TryFrom methods
    public byte[]? TryGetBytes() => this is BytesData b ? b.Value : null;
    public ConcreteFormat? TryGetFormat() => this is FormatData f ? f.Value : null;
    public Message? TryGetMessage() => this is MessageData m ? m.Value : null;
    public UInt128? TryGetNumber() => this is NumberData n ? n.Value : null;
}
