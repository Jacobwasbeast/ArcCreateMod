using ArcCreate.Kinetics;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Relays;

public sealed class SplitShaftBlockEntity : KineticBlockEntity
{
    public override ulong GetType() => CreateRotation.SplitShaftType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new SplitShaftBlockEntity();
        Clone(copy);
        return copy;
    }

    internal override float GetShaftRatio(Direction side)
    {
        BlockState state = GetState();
        return Source is BlockPos source && AxisMath.Straight(source - Pos) != side &&
               state.GetBlock() is SplitShaftBlock block
            ? block.GetOutputRatio(state)
            : 1.0f;
    }
}
