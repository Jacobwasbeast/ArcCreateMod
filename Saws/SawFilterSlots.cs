using ArcCreate.Kinetics;
using ArcCreate.Logistics.Filters;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Saws;

internal static class SawFilterSlots
{
    private const float Height = 12.5f;
    private const float Depth = 11.0f;
    private const float Pitch = 90.0f;

    internal static FilterSlot? Find(BlockState state, Direction side)
    {
        if (side != Direction.UP || FacingKineticBlock.FacingOf(state) != Direction.UP)
            return null;
        Direction towards = AxisMath.Positive(SawBlock.IsAlongFirst(state) ? DirectionAxis.X : DirectionAxis.Z);
        return new FilterSlot(state.GetValue(SawBlock.Flipped) ? towards.GetOpposite() : towards, Height, Depth, Pitch,
            true);
    }
}
