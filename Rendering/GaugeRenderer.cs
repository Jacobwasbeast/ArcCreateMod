using ArcCreate.Gauges;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class GaugeRenderer : KineticRenderer
{
    private const float Pivot = 5.75f / 16.0f;
    private const float QuarterTurn = 90.0f;

    private readonly SpinningPart _head;

    internal GaugeRenderer(SpinningPart head)
    {
        _head = head;
    }

    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        DirectionAxis axis = block.GetRotationAxis(state);
        SpinningParts.Shaft.Draw(x, y, z, AxisMath.Positive(axis), axis,
            Turned(entity.Speed, partialTicks) + GetOffset(axis, entity.Pos));
        float turn = -QuarterTurn * ((GaugeBlockEntity)entity).GetNeedle(partialTicks);
        foreach (Direction face in Direction.Values)
        {
            if (!((GaugeBlock)block).ShowsDial(entity.Level, entity.Pos, state, face))
                continue;
            _head.Draw(x, y, z, face, DirectionAxis.Y, 0.0f);
            DrawNeedle(x, y, z, face, turn);
        }
    }

    private static void DrawNeedle(float x, float y, float z, Direction face, float turn)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + 0.5f, y + 0.5f, z + 0.5f);
        GlStateManager.Rotatef(-QuarterTurn * face.Data2D - QuarterTurn, 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(-0.5f, Pivot - 0.5f, Pivot - 0.5f);
        GlStateManager.Rotatef(turn, 1.0f, 0.0f, 0.0f);
        GlStateManager.Translatef(0.0f, -Pivot, -Pivot);
        RotationParts.GaugeDial.Draw(0.0f, 0.0f, 0.0f, Direction.East, DirectionAxis.Y, 0.0f);
        GlStateManager.PopMatrix();
    }
}
