using ArcCreate.Kinetics;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;

namespace ArcCreate.Relays;

public sealed class GearboxBlockEntity : KineticBlockEntity
{
    public override ulong GetType() => CreateMod.GearboxType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new GearboxBlockEntity();
        Clone(copy);
        return copy;
    }

    internal override float GetShaftRatio(Direction side)
    {
        if (Source is not BlockPos source)
            return 1.0f;
        Direction input = AxisMath.Straight(source - Pos);
        if (input == null || input == side)
            return 1.0f;
        if (input.Axis == side.Axis)
            return -1.0f;
        return AxisMath.IsPositive(input) == AxisMath.IsPositive(side) ? -1.0f : 1.0f;
    }
}
