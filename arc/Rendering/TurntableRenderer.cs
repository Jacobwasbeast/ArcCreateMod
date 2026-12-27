using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class TurntableRenderer : KineticRenderer
{
    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        RotationParts.Turntable.Draw(x, y, z, Direction.UP, DirectionAxis.Y,
            Turned(entity.Speed, partialTicks) + GetOffset(DirectionAxis.Y, entity.Pos));
    }
}
