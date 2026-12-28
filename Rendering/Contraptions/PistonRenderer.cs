using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Contraptions;

internal sealed class PistonRenderer : KineticRenderer
{
    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        DirectionAxis axis = block.GetRotationAxis(state);
        SpinningParts.Shaft.Draw(x, y, z, AxisMath.Positive(axis), axis,
            Turned(entity.Speed, partialTicks) + GetOffset(axis, entity.Pos));
        NumberPainter.Draw(Dispatcher, entity, x, y, z);
    }
}
