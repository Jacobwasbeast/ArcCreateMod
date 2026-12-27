using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Bearings;

internal sealed class ClockworkContraption : Contraption
{
    internal const string Id = "clockwork";
    private const int DeepestHourHand = 16;
    private const string FacingTag = "Facing";
    private const string OffsetTag = "Offset";
    private const string MinuteTag = "Minute";

    private readonly HashSet<BlockPos> _otherHand = new();
    private int _offset;

    internal Direction Facing { get; private set; }
    internal bool IsMinuteHand { get; private set; }
    internal override string TypeId => Id;

    internal static (ClockworkContraption Hour, ClockworkContraption Minute) Assemble(Level level, BlockPos bearing,
        Direction facing)
    {
        var hour = new ClockworkContraption { Facing = facing };
        if (!hour.Collect(level, bearing))
            return (null, null);
        int depth = 1;
        while (depth < DeepestHourHand && hour.Blocks.ContainsKey(BlockPos.Zero.Relative(facing, depth)))
            depth++;
        if (depth == DeepestHourHand)
            return (hour, null);
        var minute = new ClockworkContraption { Facing = facing, IsMinuteHand = true, _offset = depth };
        foreach (BlockPos pos in hour.Blocks.Keys)
            minute._otherHand.Add(hour.Anchor + pos);
        return (hour, minute.Collect(level, bearing) ? minute : null);
    }

    internal override bool IsAnchor(BlockPos pos)
    {
        return pos == Anchor.Relative(Facing.GetOpposite(), _offset + 1) || _otherHand.Contains(pos);
    }

    internal override bool Stabilizes(Direction facing, BlockPos local)
    {
        return facing.Axis == Facing.Axis && local != BlockPos.Zero && local.Relative(facing) != BlockPos.Zero;
    }

    internal override void SaveDetails(CompoundTag tag)
    {
        tag.PutByte(FacingTag, (byte)Facing.Data3D);
        tag.PutInt(OffsetTag, _offset);
        tag.PutBoolean(MinuteTag, IsMinuteHand);
    }

    internal override void LoadDetails(CompoundTag tag)
    {
        Facing = Direction.From3DDataValue(tag.GetByte(FacingTag));
        _offset = tag.GetInt(OffsetTag);
        IsMinuteHand = tag.GetBoolean(MinuteTag);
    }

    private bool Collect(Level level, BlockPos bearing)
    {
        Anchor = bearing.Relative(Facing, _offset + 1);
        Search(level, null);
        if (Blocks.Count == 0)
            return false;
        WidenBoundsAround(Facing.Axis);
        return true;
    }
}
