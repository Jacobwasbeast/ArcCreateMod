using ArcCreate.Contraptions.Actors;
using ArcCreate.Logistics.Filters;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rollers;

internal static class RollerSlots
{
    private const float Height = 15.5f;
    private const float Depth = 11.0f;
    private const float Pitch = 90.0f;
    private const float Aside = 3.0f;
    private const float Reach = 1.0f / 6.0f;

    internal static FilterSlot? FindFilter(BlockState state, Direction side) => Find(state, side, Aside);

    internal static FilterSlot? FindMode(BlockState state, Direction side) => Find(state, side, -Aside);

    private static FilterSlot? Find(BlockState state, Direction side, float aside)
    {
        if (side != Direction.UP)
            return null;
        Direction facing = AttachedActorBlock.FacingOf(state);
        return new FilterSlot(facing.GetOpposite(), Height, Depth, Pitch, true)
            .Moved(facing.GetClockWise(), aside) with { Reach = Reach };
    }
}
