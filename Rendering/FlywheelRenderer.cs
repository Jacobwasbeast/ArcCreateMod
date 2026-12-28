using ArcCreate.Flywheels;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class FlywheelRenderer : KineticRenderer
{
    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        DirectionAxis axis = block.GetRotationAxis(state);
        Direction towards = AxisMath.Positive(axis);
        SpinningParts.Shaft.Draw(x, y, z, towards, axis,
            Turned(entity.Speed, partialTicks) + GetOffset(axis, entity.Pos));
        RotationParts.Flywheel.Draw(x, y, z, towards, axis, ((FlywheelBlockEntity)entity).GetAngle(partialTicks));
    }
}
