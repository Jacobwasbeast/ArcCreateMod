using ArcCreate.Logistics.Funnels;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Logistics.Chutes;

internal static class ChuteLinks
{
    internal static Direction[] Sources { get; } =
    {
        Direction.Down, Direction.North, Direction.South, Direction.West, Direction.East
    };

    internal static BlockPos GetTargetPos(BlockPos pos, Direction facing)
    {
        return facing == Direction.Down ? pos.Below() : pos.Below().Relative(facing.GetOpposite());
    }

    internal static ChuteBlockEntity FindTarget(Level level, BlockPos pos, BlockState state)
    {
        return BaseChuteBlock.FindFacing(state) is { } facing ? Find(level, GetTargetPos(pos, facing)) : null;
    }

    internal static ChuteBlockEntity FindInput(Level level, BlockPos pos, Direction source)
    {
        BlockPos from = GetSourcePos(pos, source);
        return BaseChuteBlock.FindFacing(level.GetBlockState(from)) == source ? Find(level, from) : null;
    }

    internal static int CountInputs(Level level, BlockPos pos)
    {
        int count = 0;
        foreach (Direction source in Sources)
            if (FindInput(level, pos, source) != null)
                count++;
        return count;
    }

    internal static BlockState Connect(Level level, BlockPos pos, BlockState state)
    {
        Direction facing = state.GetValue(ChuteBlock.Facing);
        bool straight = facing == Direction.Down;
        if (!straight && BaseChuteBlock.FindFacing(level.GetBlockState(GetTargetPos(pos, facing))) == null)
            return state.SetValue(ChuteBlock.Facing, Direction.Down).SetValue(ChuteBlock.Shape, ChuteShape.Normal);
        int inputs = 0;
        bool inLine = false;
        foreach (Direction source in Sources)
        {
            BlockState from = level.GetBlockState(GetSourcePos(pos, source));
            if (source == Direction.Down || from.GetBlock() is not ChuteBlock ||
                from.GetValue(ChuteBlock.Facing) != source)
                continue;
            inputs++;
            inLine |= source == facing;
        }

        ChuteShape shape = ChuteBlock.ShapeOf(state);
        if (straight)
            return inputs > 0 ? state.SetValue(ChuteBlock.Shape, ChuteShape.Intersection) :
                shape == ChuteShape.Intersection ? state.SetValue(ChuteBlock.Shape, ChuteShape.Normal) : state;
        BlockState above = level.GetBlockState(pos.Above());
        bool isSlope = inputs == 1 && inLine && BaseChuteBlock.FindFacing(above) != Direction.Down &&
                       BaseFunnelBlock.FindFacing(above) != Direction.Down;
        return state.SetValue(ChuteBlock.Shape, !isSlope ? ChuteShape.Intersection :
            shape == ChuteShape.Encased ? shape : ChuteShape.Normal);
    }

    internal static void Refresh(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() is ChuteBlock)
            SetState(level, pos, state, Connect(level, pos, state));
    }

    internal static void RefreshAround(Level level, BlockPos pos, Direction facing)
    {
        Refresh(level, GetTargetPos(pos, facing));
        foreach (Direction source in Sources)
            if (source != Direction.Down)
                Refresh(level, GetSourcePos(pos, source));
    }

    internal static void SetState(Level level, BlockPos pos, BlockState before, BlockState after)
    {
        if (before == after)
            return;
        level.SetBlock(pos, after, Block.UpdateAll, false);
        Direction from = before.GetValue(ChuteBlock.Facing);
        Direction to = after.GetValue(ChuteBlock.Facing);
        if (from != to)
        {
            Refresh(level, GetTargetPos(pos, from));
            Refresh(level, GetTargetPos(pos, to));
        }

        if (level.IsClientSide)
            return;
        Find(level, GetTargetPos(pos, from))?.Air.UpdatePull();
        Find(level, pos)?.Air.Connect();
    }

    private static BlockPos GetSourcePos(BlockPos pos, Direction source)
    {
        return source == Direction.Down ? pos.Above() : pos.Above().Relative(source);
    }

    private static ChuteBlockEntity Find(Level level, BlockPos pos)
    {
        return level.GetBlockEntity(pos) is ChuteBlockEntity chute && !chute.IsRemoved() ? chute : null;
    }
}
