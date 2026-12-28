using ArcCreate.Generators.Wheels;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class WaterWheelRenderer : KineticRenderer
{
    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        DirectionAxis axis = block.GetRotationAxis(state);
        WheelPart[] parts = WheelPart.Small;
        Direction towards = AxisMath.Positive(axis);
        if (block is LargeWaterWheelBlock)
            parts = LargeWaterWheelBlock.IsExtension(state) ? WheelPart.Extension : WheelPart.Large;
        else
            towards = FacingKineticBlock.FacingOf(state);
        parts[((WaterWheelBlockEntity)entity).Wood.Index].Draw(x, y, z, towards, axis,
            Turned(entity.Speed, partialTicks) + GetOffset(axis, entity.Pos));
    }
}
