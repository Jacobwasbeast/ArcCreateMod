using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class RelayRenderer : KineticRenderer
{
    private const float LargeToothOffset = 11.25f;

    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        DirectionAxis axis = block.GetRotationAxis(state);
        Direction towards = AxisMath.Positive(axis);
        float offset = GetOffset(axis, entity.Pos);
        float angle = Turned(entity.Speed, partialTicks) + offset;
        if (block.Cog != CogSize.Large)
        {
            SpinningPart part = block.Cog == CogSize.Small ? SpinningParts.Cogwheel : SpinningParts.Shaft;
            part.Draw(x, y, z, towards, axis, angle);
            return;
        }

        SpinningParts.CogwheelShaft.Draw(x, y, z, towards, axis, angle);
        SpinningParts.LargeCogwheel.Draw(x, y, z, towards, axis, offset == 0.0f ? angle + LargeToothOffset : angle);
    }
}
