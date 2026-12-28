using ArcCreate.Equipment.Backtanks;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Equipment;

internal sealed class BacktankRenderer : KineticRenderer
{
    private const float CogPace = 0.25f;

    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        BacktankParts parts = BacktankParts.Of((BacktankBlock)block);
        parts.Shaft.Draw(x, y, z, Direction.UP, DirectionAxis.Y,
            Turned(entity.Speed, partialTicks) + GetOffset(DirectionAxis.Y, entity.Pos));
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + 0.5f, y + 0.5f, z + 0.5f);
        parts.DrawCogs(HorizontalKineticBlock.FacingOf(state),
            (float)(RotationClock.GetTime(partialTicks) * entity.Speed * CogPace % RotationClock.FullTurn));
        GlStateManager.PopMatrix();
    }
}
