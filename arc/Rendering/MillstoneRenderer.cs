using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class MillstoneRenderer : KineticRenderer
{
    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        float angle = Turned(entity.Speed, partialTicks) + GetOffset(DirectionAxis.Y, entity.Pos);
        SpinningParts.MillstoneCog.Draw(x, y, z, Direction.UP, DirectionAxis.Y, angle);
    }
}
