using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Targets;

internal readonly record struct TrackPick(BlockPos Pos, bool IsForward, BlockPos? CurveTarget = null, int Segment = 0)
{
    private const string PickTag = "TargetTrack";
    private const string PosTag = "Pos";
    private const string ForwardTag = "Forward";
    private const string CurveTag = "Curve";
    private const string SegmentTag = "Segment";

    internal static TrackPick? Read(ItemInstance held)
    {
        return held.Tag != null && held.Tag.Contains(PickTag) ? Load(held.Tag.GetCompound(PickTag)) : null;
    }

    internal static TrackPick Load(CompoundTag tag)
    {
        return new TrackPick(BlockPos.DecompressBlockPos(tag.GetLong(PosTag)), tag.GetBoolean(ForwardTag),
            tag.Contains(CurveTag) ? BlockPos.DecompressBlockPos(tag.GetLong(CurveTag)) : null,
            tag.GetInt(SegmentTag));
    }

    internal static void Clear(ItemInstance held)
    {
        if (held.Tag == null)
            return;
        held.Tag.Remove(PickTag);
        if (held.Tag.IsEmpty())
            held.SetTag(null);
    }

    internal void Write(ItemInstance held)
    {
        CompoundTag tag = held.Tag ?? new CompoundTag();
        tag.Put(PickTag, Save());
        held.SetTag(tag);
    }

    internal TrackPick Move(BlockPos offset) => this with { Pos = Pos + offset, CurveTarget = CurveTarget + offset };

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutLong(PosTag, Pos.CompressBlockPos());
        tag.PutBoolean(ForwardTag, IsForward);
        if (CurveTarget is not { } target)
            return tag;
        tag.PutLong(CurveTag, target.CompressBlockPos());
        tag.PutInt(SegmentTag, Segment);
        return tag;
    }
}
