using ArcCreate.Generators;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class HandCrankRenderer : KineticRenderer
{
    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        Direction facing = FacingKineticBlock.FacingOf(state);
        float angle = ((HandCrankBlockEntity)entity).GetAngle(partialTicks);
        SpinningParts.CrankBase.Draw(x, y, z, facing, facing.Axis, angle + GetOffset(facing.Axis, entity.Pos));
        SpinningParts.CrankHandle.Draw(x, y, z, facing, facing.Axis, angle);
    }
}
