using ArcCreate.Kinetics;
using ArcCreate.Machines;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class MixerRenderer : KineticRenderer
{
    private const float HeadTurn = 2.0f;

    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        var mixer = (MixerBlockEntity)entity;
        float angle = Turned(entity.Speed, partialTicks) + GetOffset(DirectionAxis.Y, entity.Pos);
        SpinningParts.CogwheelRim.Draw(x, y, z, Direction.UP, DirectionAxis.Y, angle);
        float lowered = y - mixer.GetHeadOffset(partialTicks);
        SpinningParts.MixerPole.Draw(x, lowered, z, Direction.UP, DirectionAxis.Y, 0.0f);
        SpinningParts.MixerHead.Draw(x, lowered, z, Direction.UP, DirectionAxis.Y,
            Turned(mixer.HeadSpeed * HeadTurn, partialTicks));
    }
}
