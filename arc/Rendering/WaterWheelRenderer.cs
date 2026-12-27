using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class WaterWheelRenderer : KineticRenderer
{
    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        Direction facing = FacingKineticBlock.FacingOf(state);
        SpinningParts.WaterWheel.Draw(x, y, z, facing, facing.Axis,
            Turned(entity.Speed, partialTicks) + GetOffset(facing.Axis, entity.Pos));
    }
}
