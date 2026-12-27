using ArcCreate.Contraptions.Elevators;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Contraptions;

internal sealed class ElevatorPulleyRenderer : KineticRenderer
{
    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        var pulley = (ElevatorPulleyBlockEntity)entity;
        DirectionAxis axis = block.GetRotationAxis(state);
        SpinningParts.Shaft.Draw(x, y, z, AxisMath.Positive(axis), axis,
            Turned(entity.Speed, partialTicks) + GetOffset(axis, entity.Pos));
        ElevatorBelt.Draw(entity.Level, entity.Pos, HorizontalKineticBlock.FacingOf(state), x, y, z,
            pulley.GetOffset(partialTicks), pulley.ShowsCable);
    }
}
