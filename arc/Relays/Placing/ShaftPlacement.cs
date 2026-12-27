using ArcCreate.Kinetics;
using ArcCreate.Settings.Server;
using ArcCreate.Steam;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Relays.Placing;

internal static class ShaftPlacement
{
    internal static PlacementSpot? Find(Level level, BlockPos pos, HitPoint hit, ShaftBlock placed)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() is not (ShaftBlock { Cog: CogSize.None } or PoweredShaftBlock))
            return null;
        DirectionAxis axis = ((KineticBlock)state.GetBlock()).GetRotationAxis(state);
        Direction near = hit.FindNearestAlong(axis);
        return FindEnd(level, pos, near, placed) ?? FindEnd(level, pos, near.GetOpposite(), placed);
    }

    private static PlacementSpot? FindEnd(Level level, BlockPos pos, Direction along, ShaftBlock placed)
    {
        for (int i = 1; i <= EquipmentSettings.AssistRange.Value; i++)
        {
            BlockPos next = pos.Relative(along, i);
            BlockState state = level.GetBlockState(next);
            if (state.GetBlock() is ShaftBlock or PoweredShaftBlock &&
                ((KineticBlock)state.GetBlock()).GetRotationAxis(state) == along.Axis)
                continue;
            BlockState extended = placed.GetPlaced(level, next, along.Axis);
            return PlacementAid.IsFree(level, next) && placed.CanStand(level, next, extended)
                ? new PlacementSpot(next, extended)
                : null;
        }

        return null;
    }
}
