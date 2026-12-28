using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class MotorRenderer : KineticRenderer
{
    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        Direction facing = FacingKineticBlock.FacingOf(state);
        SpinningParts.ShaftHalf.Draw(x, y, z, facing, facing.Axis,
            Turned(entity.Speed, partialTicks) + GetOffset(facing.Axis, entity.Pos));
        NumberPainter.Draw(Dispatcher, entity, x, y, z);
    }
}
