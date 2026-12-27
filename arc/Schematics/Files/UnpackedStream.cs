using System.IO;
using System.IO.Compression;
using ConsolesForever.Util.Io;

namespace ArcCreate.Schematics.Files;

internal sealed class UnpackedStream : InputStream
{
    private const int BufferSize = 16 * 1024;

    private readonly GZipStream _source;
    private readonly byte[] _buffer = new byte[BufferSize];
    private int _next;
    private int _count;

    internal UnpackedStream(byte[] file)
    {
        _source = new GZipStream(new MemoryStream(file), CompressionMode.Decompress);
    }

    internal int Position { get; private set; }

    public override int Read()
    {
        if (_next == _count)
            Fill();
        return _buffer[_next++];
    }

    public override int Read(byte[] data) => Read(data, 0, (uint)data.Length);

    public override int Read(byte[] data, uint offset, uint length)
    {
        for (uint i = 0; i < length; i++)
            data[offset + i] = (byte)Read();
        return (int)length;
    }

    public override long Skip(long count)
    {
        for (long left = count; left > 0; left--)
            Read();
        return count;
    }

    public override void Close() => _source.Dispose();

    private void Fill()
    {
        Position += _count;
        _next = 0;
        _count = _source.Read(_buffer, 0, BufferSize);
        if (_count <= 0 || Position > SchematicLimits.LargestUnpacked)
            throw new InvalidDataException("The schematic is cut off or too large.");
    }
}
