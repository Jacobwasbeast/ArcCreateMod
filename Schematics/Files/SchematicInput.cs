using System.IO;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Io;

namespace ArcCreate.Schematics.Files;

internal sealed class SchematicInput : DataInputStream
{
    private const int DeepestTag = 64;
    private const int MostListed = 65536;
    private const int ShortSize = 2;
    private const int IntSize = 4;
    private const int LongSize = 8;

    private readonly UnpackedStream _source;
    private int _listDepth;
    private int _kept;

    internal SchematicInput(byte[] file) : this(new UnpackedStream(file))
    {
    }

    private SchematicInput(UnpackedStream source) : base(source)
    {
        _source = source;
    }

    public override void CheckNbtBytes(long bytes) => Require(bytes is >= 0 and <= SchematicLimits.MostData);

    public override void EnterNbtList(byte type, int count)
    {
        Require(++_listDepth <= DeepestTag && count <= MostListed);
    }

    public override void LeaveNbtList() => _listDepth--;

    internal void Open()
    {
        Require(ReadByte() == Tag.TagCompound);
        SkipString();
    }

    internal byte ReadType(out string name)
    {
        byte type = ReadByte();
        name = type == Tag.TagEnd ? "" : ReadUTF();
        return type;
    }

    internal int ReadListStart(byte type, out byte elementType)
    {
        Require(type == Tag.TagList);
        elementType = ReadByte();
        return ReadInt();
    }

    internal Tag ReadTag(byte type)
    {
        int start = _source.Position;
        Tag tag = Tag.NewTag(type);
        Require(tag != null);
        tag.Load(this, 0);
        _kept += _source.Position - start;
        Require(_kept <= SchematicLimits.MostData);
        return tag;
    }

    internal void ReadInts(byte type, int[] values)
    {
        if (type == Tag.TagIntArray)
        {
            Require(ReadInt() == values.Length);
        }
        else
        {
            int count = ReadListStart(type, out byte elementType);
            Require(elementType == Tag.TagInt && count == values.Length);
        }

        for (int i = 0; i < values.Length; i++)
            values[i] = ReadInt();
    }

    internal void SkipTag(byte type, int depth = 0)
    {
        Require(depth <= DeepestTag);
        switch (type)
        {
            case Tag.TagByte:
                Skip(1);
                break;
            case Tag.TagShort:
                Skip(ShortSize);
                break;
            case Tag.TagInt:
            case Tag.TagFloat:
                Skip(IntSize);
                break;
            case Tag.TagLong:
            case Tag.TagDouble:
                Skip(LongSize);
                break;
            case Tag.TagString:
                SkipString();
                break;
            case Tag.TagByteArray:
                Skip(ReadInt());
                break;
            case Tag.TagIntArray:
                Skip((long)ReadInt() * IntSize);
                break;
            case Tag.TagLongArray:
                Skip((long)ReadInt() * LongSize);
                break;
            case Tag.TagList:
                int count = ReadListStart(type, out byte elementType);
                for (int i = 0; i < count; i++)
                    SkipTag(elementType, depth + 1);
                break;
            case Tag.TagCompound:
                for (byte inner = ReadByte(); inner != Tag.TagEnd; inner = ReadByte())
                {
                    SkipString();
                    SkipTag(inner, depth + 1);
                }

                break;
            default:
                Require(false);
                break;
        }
    }

    internal static void Require(bool isFine)
    {
        if (!isFine)
            throw new InvalidDataException("The schematic is damaged.");
    }

    private void SkipString() => Skip(ReadUnsignedShort());
}
