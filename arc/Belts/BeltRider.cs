using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcCreate.Belts;

internal sealed class BeltRider
{
    internal BeltRider(Entity entity, BlockPos pos, BeltPart part)
    {
        Entity = entity;
        Touch(pos, part);
    }

    internal Entity Entity { get; }
    internal BlockPos Pos { get; private set; }
    internal BeltPart Part { get; private set; }
    internal int TicksSinceTouch { get; set; }

    internal void Touch(BlockPos pos, BeltPart part)
    {
        Pos = pos;
        Part = part;
        TicksSinceTouch = 0;
    }
}
