using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration.Metalwork;

internal static class GirderWrench
{
    private const int UpdateFlags = Block.UpdateClients | Block.UpdateNoObservers;

    internal static bool Toggle(Level level, BlockPos pos, BlockState state, float hitX, float hitY,
        float hitZ)
    {
        if (GirderBlock.IsPole(state))
            return false;
        Direction nearest = null;
        foreach (Direction side in PlacementAssist.SortByDistance(hitX, hitY, hitZ))
        {
            if (side.Axis != DirectionAxis.Y || !CanToggle(level, pos, state, side))
                continue;
            nearest = side;
            break;
        }

        if (nearest == null)
            return false;
        if (level.IsClientSide)
            return true;
        bool isUp = nearest == Direction.UP;
        level.SetBlock(pos, GirderBlock.Toggle(state, isUp ? GirderBlock.Top : GirderBlock.Bottom), UpdateFlags,
            false);
        BlockPos otherPos = pos.Relative(nearest);
        BlockState other = level.GetBlockState(otherPos);
        if (other.GetBlock() is GirderBlock)
            level.SetBlock(otherPos, GirderBlock.Toggle(other, isUp ? GirderBlock.Bottom : GirderBlock.Top),
                UpdateFlags, false);
        return true;
    }

    private static bool CanToggle(Level level, BlockPos pos, BlockState state, Direction side)
    {
        BlockState other = level.GetBlockState(pos.Relative(side));
        return IsBeam(state) && (other.GetBlock() is not GirderBlock || IsBeam(other));
    }

    private static bool IsBeam(BlockState state)
    {
        return GirderBlock.Reaches(state, DirectionAxis.X) != GirderBlock.Reaches(state, DirectionAxis.Z);
    }
}
