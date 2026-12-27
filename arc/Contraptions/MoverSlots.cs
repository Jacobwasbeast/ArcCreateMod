using ArcCreate.Logistics.Filters;
using ConsolesForever.Core;

namespace ArcCreate.Contraptions;

internal static class MoverSlots
{
    private const float Depth = 15.5f;
    private const float Retreat = -2.0f;

    internal static FilterSlot FindTop() => FilterSlot.Centred(Direction.UP, Depth, Direction.South);

    internal static FilterSlot? Find(Direction side, Direction facing, DirectionAxis covered = null)
    {
        if (side.Axis == facing.Axis || side.Axis == covered)
            return null;
        return FilterSlot.Centred(side, Depth, facing.GetOpposite()).Moved(facing, Retreat);
    }
}
