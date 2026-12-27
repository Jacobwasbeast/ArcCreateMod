using ArcCreate.Kinetics;
using ArcCreate.Machines;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class PressRenderer : KineticRenderer
{
    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        DirectionAxis axis = block.GetRotationAxis(state);
        float angle = Turned(entity.Speed, partialTicks) + GetOffset(axis, entity.Pos);
        SpinningParts.Shaft.Draw(x, y, z, AxisMath.Positive(axis), axis, angle);
        float lowered = ((PressBlockEntity)entity).GetHeadOffset(partialTicks);
        SpinningParts.PressHead.Draw(x, y - lowered, z, HorizontalKineticBlock.FacingOf(state), axis, 0.0f);
    }
}
