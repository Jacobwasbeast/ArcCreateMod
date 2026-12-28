using ArcCreate.Contraptions.Pulleys;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Contraptions;

internal sealed class RopePulleyRenderer : KineticRenderer
{
    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        var pulley = (RopePulleyBlockEntity)entity;
        DirectionAxis axis = block.GetRotationAxis(state);
        SpinningParts.Shaft.Draw(x, y, z, AxisMath.Positive(axis), axis,
            Turned(entity.Speed, partialTicks) + GetOffset(axis, entity.Pos));
        NumberPainter.Draw(Dispatcher, entity, x, y, z);
        float offset = pulley.GetOffset(partialTicks);
        HangingRope.Pulley.DrawCoil(x, y, z, axis, offset);
        BindTexture(Textures.BlocksLocation);
        HangingRope.Pulley.DrawRope(entity.Level, entity.Pos, x, y, z, offset, pulley.ShowsCable);
    }
}
