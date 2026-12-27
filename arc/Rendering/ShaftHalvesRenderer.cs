using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class ShaftHalvesRenderer : KineticRenderer
{
    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        foreach (Direction side in Direction.Values)
        {
            if (!block.HasShaftTowards(state, side))
                continue;
            float angle = Turned(entity.Speed * entity.GetShaftRatio(side), partialTicks);
            SpinningParts.ShaftHalf.Draw(x, y, z, side, side.Axis, angle + GetOffset(side.Axis, entity.Pos));
        }
    }
}
