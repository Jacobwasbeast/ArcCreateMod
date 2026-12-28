using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Placement;

internal readonly record struct TrackStart(BlockPos Pos, Vector3d Axis, Vector3d Normal, Vector3d End)
{
    private const string StartTag = "ConnectingFrom";
    private const string PosTag = "Pos";
    private const string AxisTag = "Axis";
    private const string NormalTag = "Normal";
    private const string EndTag = "End";

    internal static bool Exists(ItemInstance held) => held.Tag != null && held.Tag.Contains(StartTag);

    internal static TrackStart? Read(ItemInstance held)
    {
        if (!Exists(held))
            return null;
        CompoundTag tag = held.Tag.GetCompound(StartTag);
        return new TrackStart(BlockPos.DecompressBlockPos(tag.GetLong(PosTag)), CurveData.ReadVector(tag, AxisTag),
            CurveData.ReadVector(tag, NormalTag), CurveData.ReadVector(tag, EndTag));
    }

    internal static TrackStart Find(BlockPos pos, BlockState state, Vector3d look)
    {
        TrackShape shape = TrackBlock.ShapeOf(state);
        Vector3d axis = FindAxis(shape, look);
        return new TrackStart(pos, axis, shape.Normal, GetEnd(pos, axis));
    }

    internal static Vector3d GetEnd(BlockPos pos, Vector3d axis)
    {
        return Vector3d.CentreOf(pos) + new Vector3d(0.0, axis.Y == 0.0 ? -0.5 : 0.0, 0.0) + axis * 0.5;
    }

    internal static void Clear(ItemInstance held)
    {
        if (!Exists(held))
            return;
        held.Tag.Remove(StartTag);
        if (held.Tag.IsEmpty())
            held.SetTag(null);
    }

    internal void Write(ItemInstance held)
    {
        var start = new CompoundTag();
        start.PutLong(PosTag, Pos.CompressBlockPos());
        start.Put(AxisTag, CurveData.Write(Axis));
        start.Put(NormalTag, CurveData.Write(Normal));
        start.Put(EndTag, CurveData.Write(End));
        CompoundTag tag = held.Tag ?? new CompoundTag();
        tag.Put(StartTag, start);
        held.SetTag(tag);
    }

    private static Vector3d FindAxis(TrackShape shape, Vector3d look)
    {
        Vector3d best = shape.Axes[0];
        double nearest = double.MaxValue;
        foreach (Vector3d axis in shape.Axes)
            for (int side = 1; side >= -1; side -= 2)
            {
                double distance = (axis.Normalize() - look * side).LengthSquared;
                if (distance > nearest)
                    continue;
                nearest = distance;
                best = axis;
            }

        return best.X * look.X + best.Z * look.Z < 0.0 ? best * -1.0 : best;
    }
}
