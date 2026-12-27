using ArcCreate.Contraptions.Bearings;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Contraptions;

internal sealed class BearingRenderer : KineticRenderer
{
    private readonly SpinningPart _top;

    internal BearingRenderer(SpinningPart top)
    {
        _top = top;
    }

    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        Direction facing = FacingKineticBlock.FacingOf(state);
        _top.Draw(x, y, z, facing, facing.Axis, ((BearingBlockEntity)entity).GetAngle(partialTicks));
        SpinningParts.ShaftHalf.Draw(x, y, z, facing.GetOpposite(), facing.Axis,
            Turned(entity.Speed, partialTicks) + GetOffset(facing.Axis, entity.Pos));
        NumberPainter.Draw(Dispatcher, entity, x, y, z);
    }
}
