using ArcCreate.Belts;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Arms.Points;

internal sealed class BeltPoint : ArmPoint
{
    internal BeltPoint(ArmPointType type, Level level, BlockPos pos) : base(type, level, pos)
    {
    }

    internal override void Hold()
    {
        if (Level.GetBlockEntity(Pos) is BeltBlockEntity belt)
            belt.Controller?.Items.Pin(belt.Index);
    }
}
