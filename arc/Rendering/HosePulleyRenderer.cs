using ArcCreate.Fluids.Hoses;
using ArcCreate.Kinetics;
using ArcCreate.Rendering.Contraptions;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class HosePulleyRenderer : KineticRenderer
{
    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        DirectionAxis axis = block.GetRotationAxis(state);
        SpinningParts.Shaft.Draw(x, y, z, AxisMath.Positive(axis), axis,
            Turned(entity.Speed, partialTicks) + GetOffset(axis, entity.Pos));
        float offset = ((HosePulleyBlockEntity)entity).GetOffset(partialTicks);
        HangingRope.Hose.DrawCoil(x, y, z, axis, offset);
        BindTexture(Textures.BlocksLocation);
        HangingRope.Hose.DrawRope(entity.Level, entity.Pos, x, y, z, offset, true);
    }
}
