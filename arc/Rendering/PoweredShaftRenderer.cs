using ArcCreate.Kinetics;
using ArcCreate.Steam;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class PoweredShaftRenderer : KineticRenderer
{
    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        DirectionAxis axis = block.GetRotationAxis(state);
        RotationParts.PoweredShaft.Draw(x, y, z, AxisMath.Positive(axis), axis,
            ((PoweredShaftBlockEntity)entity).GetAngle(partialTicks));
    }
}
