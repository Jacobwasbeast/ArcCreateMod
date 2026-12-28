using ArcCreate.Kinetics;
using ArcCreate.Logistics.Depots;
using ArcCreate.Logistics.Ejectors;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class EjectorRenderer : KineticRenderer
{
    private const float FullOpening = 70.0f;
    private const float HingeY = 11.25f / 16.0f;
    private const float HingeZ = 0.75f / 16.0f;
    private const float QuarterTurn = 90.0f;
    private const float HalfTurn = 180.0f;
    private const float TumbleHeight = 2.0f / 16.0f;
    private const float TumbleDepth = -1.0f / 16.0f;
    private const float TumblePerTick = 40.0f;
    private const float ItemScale = 0.5f;

    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        var ejector = (EjectorBlockEntity)entity;
        DirectionAxis axis = block.GetRotationAxis(state);
        SpinningParts.Shaft.Draw(x, y, z, AxisMath.Positive(axis), axis,
            Turned(ejector.Speed, partialTicks) + GetOffset(axis, ejector.Pos));
        float angle = -QuarterTurn * HorizontalKineticBlock.FacingOf(state).Data2D;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x, y, z);
        TurnAround(HalfTurn + angle);
        GlStateManager.Translatef(0.0f, HingeY, HingeZ);
        GlStateManager.Rotatef(-FullOpening * ejector.GetOpening(partialTicks), 1.0f, 0.0f, 0.0f);
        GlStateManager.Translatef(0.0f, -HingeY, -HingeZ);
        MachineParts.EjectorTop.DrawCentred();
        TurnAround(-HalfTurn - angle);
        DepotRenderer.DrawItems(((IDepot)ejector).Items, (x, y, z), partialTicks);
        GlStateManager.PopMatrix();
        double end = ejector.FlightTime;
        foreach (FlyingItem item in ejector.Flying)
            if (item.Time + partialTicks <= end)
                DrawFlying(ejector, item, item.Time + partialTicks, angle, x, y, z);
        NumberPainter.Draw(Dispatcher, ejector, x, y, z);
    }

    private static void TurnAround(float degrees)
    {
        GlStateManager.Translatef(0.5f, 0.5f, 0.5f);
        GlStateManager.Rotatef(degrees, 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(-0.5f, -0.5f, -0.5f);
    }

    private static void DrawFlying(EjectorBlockEntity ejector, FlyingItem item, float time, float angle, float x,
        float y, float z)
    {
        (double flownX, double flownY, double flownZ) = ejector.Arc.GetPoint(time, ejector.Facing);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + (float)flownX, y + (float)flownY + TumbleHeight, z + (float)flownZ + TumbleDepth);
        GlStateManager.Scalef(ItemScale, ItemScale, ItemScale);
        GlStateManager.Rotatef(angle, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(time * TumblePerTick, 1.0f, 0.0f, 0.0f);
        GlStateManager.Translatef(0.0f, -TumbleHeight, -TumbleDepth);
        Minecraft.GetInstance().ItemRenderer.RenderStatic(item.Stack, null, TransformType.Fixed, 1.0f, false, null);
        GlStateManager.PopMatrix();
    }
}
