using ArcCreate.Contraptions.Gantries;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Contraptions;

internal sealed class GantryShaftRenderer : KineticRenderer
{
    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        Direction facing = FacingKineticBlock.FacingOf(state);
        SpinningPart shaft = GantryParts.GetShaft(state.GetValue(GantryShaftBlock.Part),
            state.GetValue(GantryShaftBlock.Powered), !AxisMath.IsPositive(facing));
        shaft.Draw(x, y, z, facing, facing.Axis,
            Turned(entity.Speed, partialTicks) + GetOffset(facing.Axis, entity.Pos));
    }
}
