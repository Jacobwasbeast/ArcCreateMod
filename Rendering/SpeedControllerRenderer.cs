using ArcCreate.Kinetics;
using ArcCreate.Regulators;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class SpeedControllerRenderer : KineticRenderer
{
    private const float QuarterTurn = 90.0f;

    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        DirectionAxis axis = block.GetRotationAxis(state);
        SpinningParts.Shaft.Draw(x, y, z, AxisMath.Positive(axis), axis,
            Turned(entity.Speed, partialTicks) + GetOffset(axis, entity.Pos));
        if (((SpeedControllerBlockEntity)entity).HasBracket)
            RotationParts.ControllerBracket.Draw(x, y + 1.0f, z, Direction.North, DirectionAxis.Y,
                axis == DirectionAxis.X ? 2.0f * QuarterTurn : QuarterTurn);
        NumberPainter.Draw(Dispatcher, entity, x, y, z);
    }
}
