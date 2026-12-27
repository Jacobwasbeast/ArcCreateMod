using System.IO;
using System.IO.Compression;
using ConsolesForever.Util.Io;

namespace ArcCreate.Schematics.Files;

internal sealed class PackedOutput : OutputStream
{
    private const int BufferSize = 16 * 1024;

    private readonly MemoryStream _file = new();
    private readonly GZipStream _packer;
    private readonly byte[] _buffer = new byte[BufferSize];
    private int _count;

    internal PackedOutput()
    {
        _packer = new GZipStream(_file, CompressionLevel.Optimal, true);
    }

    public override void Write(uint value)
    {
        if (_count == BufferSize)
            Flush();
        _buffer[_count++] = (byte)value;
    }

    public override void Write(byte[] data) => Write(data, 0, (uint)data.Length);

    public override void Write(byte[] data, uint offset, uint length)
    {
        for (uint i = 0; i < length; i++)
            Write(data[offset + i]);
    }

    public override void Flush()
    {
        _packer.Write(_buffer, 0, _count);
        _count = 0;
    }

    public override void Close()
    {
        Flush();
        _packer.Dispose();
    }

    internal byte[] GetFile() => _file.ToArray();
}
