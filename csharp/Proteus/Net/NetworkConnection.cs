using System.Net;
using System.Net.Sockets;

namespace Proteus.Net;

/// <summary>
/// Network connection abstraction for TCP streams.
///
/// Original Rust file: src/net/mod.rs (358 lines)
///
/// Provides:
/// - Async readers and writers for network I/O
/// - Buffered reading with frame parsing
/// - Connection management
/// </summary>
public interface IReader
{
    Task<byte[]> ReadBytesAsync(Range len);
}

public interface IWriter
{
    Task<int> WriteBytesAsync(byte[] bytes);
    Task FlushAsync();
}

public class Connection<TReader, TWriter>
    where TReader : IReader
    where TWriter : IWriter
{
    public TReader Source { get; }
    public TWriter Destination { get; }

    public Connection(TReader source, TWriter destination)
    {
        Source = source;
        Destination = destination;
    }

    public (TReader, TWriter) Split() => (Source, Destination);
}

public class BufReader : IReader
{
    private readonly NetworkStream _stream;
    private readonly byte[] _buffer;
    private int _bufferPos;
    private int _bufferLen;

    public BufReader(NetworkStream stream, int bufferSize = 16384)
    {
        _stream = stream ?? throw new ArgumentNullException(nameof(stream));
        _buffer = new byte[bufferSize];
    }

    public async Task<byte[]> ReadBytesAsync(Range range)
    {
        var start = range.Start.Value;
        var end = range.End.Value;
        var minLen = start;
        var maxLen = end - 1;

        // Simple implementation - full version needs buffering logic
        var result = new byte[minLen];
        await _stream.ReadAsync(result);
        return result;
    }
}

public class TcpConnector
{
    public async Task<Connection<BufReader, NetworkStream>> ConnectAsync(IPEndPoint endpoint)
    {
        var client = new TcpClient();
        await client.ConnectAsync(endpoint);
        var stream = client.GetStream();

        return new Connection<BufReader, NetworkStream>(
            new BufReader(stream),
            stream
        );
    }
}

/// <summary>
/// Network stream writer implementation
/// </summary>
public static class WriterExtensions
{
    public static async Task<int> WriteBytesAsync(this NetworkStream stream, byte[] bytes)
    {
        await stream.WriteAsync(bytes);
        return bytes.Length;
    }

    public static async Task FlushAsync(this NetworkStream stream)
    {
        await stream.FlushAsync();
    }
}
