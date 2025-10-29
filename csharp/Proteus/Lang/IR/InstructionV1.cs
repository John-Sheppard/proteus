using Proteus.Lang.Types;

namespace Proteus.Lang.IR;

public enum ReadNetLength
{
    Identifier,
    IdentifierMinus,
    IdentifierMinusMinus,
    Range
}

public class ReadNetLengthSpec
{
    public ReadNetLength Type { get; }
    public Identifier? Id1 { get; }
    public Identifier? Id2 { get; }
    public int? Value1 { get; }
    public int? Value2 { get; }
    public Range? Range { get; }

    private ReadNetLengthSpec(ReadNetLength type, Identifier? id1 = null, Identifier? id2 = null,
        int? value1 = null, int? value2 = null, Range? range = null)
    {
        Type = type;
        Id1 = id1;
        Id2 = id2;
        Value1 = value1;
        Value2 = value2;
        Range = range;
    }

    public static ReadNetLengthSpec FromIdentifier(Identifier id) =>
        new(ReadNetLength.Identifier, id1: id);

    public static ReadNetLengthSpec FromIdentifierMinus(Identifier id, int value) =>
        new(ReadNetLength.IdentifierMinus, id1: id, value1: value);

    public static ReadNetLengthSpec FromIdentifierMinusMinus(Identifier id1, Identifier id2, int value) =>
        new(ReadNetLength.IdentifierMinusMinus, id1: id1, id2: id2, value1: value);

    public static ReadNetLengthSpec FromRange(Range range) =>
        new(ReadNetLength.Range, range: range);
}

public abstract class InstructionV1
{
    public sealed class ComputeLength : InstructionV1
    {
        public ComputeLengthArgs Args { get; }
        public ComputeLength(ComputeLengthArgs args) => Args = args;
    }

    public sealed class ConcretizeFormat : InstructionV1
    {
        public ConcretizeFormatArgs Args { get; }
        public ConcretizeFormat(ConcretizeFormatArgs args) => Args = args;
    }

    public sealed class CreateMessage : InstructionV1
    {
        public CreateMessageArgs Args { get; }
        public CreateMessage(CreateMessageArgs args) => Args = args;
    }

    public sealed class DecryptField : InstructionV1
    {
        public DecryptFieldArgs Args { get; }
        public DecryptField(DecryptFieldArgs args) => Args = args;
    }

    public sealed class EncryptField : InstructionV1
    {
        public EncryptFieldArgs Args { get; }
        public EncryptField(EncryptFieldArgs args) => Args = args;
    }

    public sealed class GetArrayBytes : InstructionV1
    {
        public GetArrayBytesArgs Args { get; }
        public GetArrayBytes(GetArrayBytesArgs args) => Args = args;
    }

    public sealed class GetNumericValue : InstructionV1
    {
        public GetNumericValueArgs Args { get; }
        public GetNumericValue(GetNumericValueArgs args) => Args = args;
    }

    public sealed class InitFixedSharedKey : InstructionV1
    {
        public InitFixedSharedKeyArgs Args { get; }
        public InitFixedSharedKey(InitFixedSharedKeyArgs args) => Args = args;
    }

    public sealed class ReadApp : InstructionV1
    {
        public ReadAppArgs Args { get; }
        public ReadApp(ReadAppArgs args) => Args = args;
    }

    public sealed class ReadNet : InstructionV1
    {
        public ReadNetArgs Args { get; }
        public ReadNet(ReadNetArgs args) => Args = args;
    }

    public sealed class SetArrayBytes : InstructionV1
    {
        public SetArrayBytesArgs Args { get; }
        public SetArrayBytes(SetArrayBytesArgs args) => Args = args;
    }

    public sealed class SetNumericValue : InstructionV1
    {
        public SetNumericValueArgs Args { get; }
        public SetNumericValue(SetNumericValueArgs args) => Args = args;
    }

    public sealed class WriteApp : InstructionV1
    {
        public WriteAppArgs Args { get; }
        public WriteApp(WriteAppArgs args) => Args = args;
    }

    public sealed class WriteNet : InstructionV1
    {
        public WriteNetArgs Args { get; }
        public WriteNet(WriteNetArgs args) => Args = args;
    }

    public sealed class WriteNetTwice : InstructionV1
    {
        public WriteNetTwiceArgs Args { get; }
        public WriteNetTwice(WriteNetTwiceArgs args) => Args = args;
    }

    public sealed class SaveKey : InstructionV1
    {
        public SaveKeyArgs Args { get; }
        public SaveKey(SaveKeyArgs args) => Args = args;
    }
}

// Instruction argument classes
public record ComputeLengthArgs(Identifier FromMsgHeapId, Identifier FromFieldId, Identifier ToHeapId);
public record ConcretizeFormatArgs(AbstractFormat FromFormat, Identifier ToHeapId, Identifier? PaddingField, int? BlockSizeBytes);
public record CreateMessageArgs(Identifier FromFormatHeapId, Identifier ToHeapId);
public record DecryptFieldArgs(Identifier FromMsgHeapId, Identifier FromCiphertextFieldId, Identifier? FromMacFieldId, Identifier ToPlaintextHeapId);
public record EncryptFieldArgs(Identifier FromMsgHeapId, Identifier FromFieldId, Identifier ToCiphertextHeapId, Identifier? ToMacHeapId);
public record GetArrayBytesArgs(Identifier FromMsgHeapId, Identifier FromFieldId, Identifier ToHeapId);
public record GetNumericValueArgs(Identifier FromMsgHeapId, Identifier FromFieldId, Identifier ToHeapId);
public record InitFixedSharedKeyArgs(string Password, Role Role);
public record ReadAppArgs(Range FromLen, Identifier ToHeapId);
public record ReadNetArgs(ReadNetLengthSpec FromLen, Identifier ToHeapId);
public record SetArrayBytesArgs(Identifier FromHeapId, Identifier ToMsgHeapId, Identifier ToFieldId);
public record SetNumericValueArgs(Identifier FromHeapId, Identifier ToMsgHeapId, Identifier ToFieldId);
public record WriteAppArgs(Identifier FromMsgHeapId, Identifier FromFieldId);
public record WriteNetArgs(Identifier FromMsgHeapId);
public record WriteNetTwiceArgs(Identifier FromMsgHeapId, int LenFirstWrite);
public record SaveKeyArgs(Identifier FromMsgHeapId, Identifier FromFieldId, PubkeyEncoding PubkeyEncoding);
