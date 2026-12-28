using Arc.Api.Networking;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Curves;

internal static class CurveData
{
    private const string FirstTag = "First";
    private const string SecondTag = "Second";
    private const string PrimaryTag = "Primary";
    private const string GirderTag = "Girder";
    private const string BlockTag = "Block";
    private const string StartTag = "Start";
    private const string AxisTag = "Axis";
    private const string NormalTag = "Normal";
    private const string LiftTag = "Lift";

    internal static CompoundTag Write(Curve curve, BlockPos origin)
    {
        BlockPos offset = BlockPos.Zero - origin;
        var tag = new CompoundTag();
        tag.Put(FirstTag, Write(curve.First.Move(offset)));
        tag.Put(SecondTag, Write(curve.Second.Move(offset)));
        tag.PutBoolean(PrimaryTag, curve.IsPrimary);
        tag.PutBoolean(GirderTag, curve.HasGirder);
        return tag;
    }

    internal static Curve Read(CompoundTag tag, BlockPos origin)
    {
        return new Curve(Read(tag.GetCompound(FirstTag)).Move(origin), Read(tag.GetCompound(SecondTag)).Move(origin),
            tag.GetBoolean(PrimaryTag), tag.GetBoolean(GirderTag));
    }

    internal static ListTag Write(Vector3d vector)
    {
        var list = new ListTag();
        list.Add(new DoubleTag(vector.X));
        list.Add(new DoubleTag(vector.Y));
        list.Add(new DoubleTag(vector.Z));
        return list;
    }

    internal static Vector3d ReadVector(CompoundTag tag, string name)
    {
        ListTag list = tag.GetList(name, Tag.TagDouble);
        return new Vector3d(list.GetDouble(0), list.GetDouble(1), list.GetDouble(2));
    }

    internal static void Write(PacketByteBuf buffer, Curve curve)
    {
        Write(buffer, curve.First);
        Write(buffer, curve.Second);
        buffer.WriteBoolean(curve.IsPrimary).WriteBoolean(curve.HasGirder);
    }

    internal static Curve ReadCurve(PacketByteBuf buffer)
    {
        CurveEnd first = ReadEnd(buffer);
        return new Curve(first, ReadEnd(buffer), buffer.ReadBoolean(), buffer.ReadBoolean());
    }

    internal static void Write(PacketByteBuf buffer, Vector3d vector)
    {
        buffer.WriteDouble(vector.X).WriteDouble(vector.Y).WriteDouble(vector.Z);
    }

    internal static Vector3d ReadVector(PacketByteBuf buffer)
    {
        return new Vector3d(buffer.ReadDouble(), buffer.ReadDouble(), buffer.ReadDouble());
    }

    private static void Write(PacketByteBuf buffer, CurveEnd end)
    {
        buffer.WriteBlockPos(end.Block);
        Write(buffer, end.Start);
        Write(buffer, end.Axis);
        Write(buffer, end.Normal);
        buffer.WriteByte(end.Lift);
    }

    private static CurveEnd ReadEnd(PacketByteBuf buffer)
    {
        return new CurveEnd(buffer.ReadBlockPos(), ReadVector(buffer), ReadVector(buffer), ReadVector(buffer),
            buffer.ReadByte());
    }

    private static CompoundTag Write(CurveEnd end)
    {
        var tag = new CompoundTag();
        tag.PutLong(BlockTag, end.Block.CompressBlockPos());
        tag.Put(StartTag, Write(end.Start));
        tag.Put(AxisTag, Write(end.Axis));
        tag.Put(NormalTag, Write(end.Normal));
        tag.PutInt(LiftTag, end.Lift);
        return tag;
    }

    private static CurveEnd Read(CompoundTag tag)
    {
        return new CurveEnd(BlockPos.DecompressBlockPos(tag.GetLong(BlockTag)), ReadVector(tag, StartTag),
            ReadVector(tag, AxisTag), ReadVector(tag, NormalTag), tag.GetInt(LiftTag));
    }
}
