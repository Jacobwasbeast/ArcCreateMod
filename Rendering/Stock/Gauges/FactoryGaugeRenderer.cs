using ArcCreate.Logistics.Filters;
using ArcCreate.Stock.Gauges;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Stock.Gauges;

internal sealed class FactoryGaugeRenderer : BlockEntityRenderer
{
    private const float DetailRange = 32.0f;
    private const float LabelRange = 10.0f;
    private const float HalfTurn = 180.0f;
    private const float Middle = 0.5f;

    private readonly BlockEntityRenderDispatcher _dispatcher;

    internal FactoryGaugeRenderer(BlockEntityRenderDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var gauge = (FactoryGaugeBlockEntity)blockEntity;
        BlockState state = gauge.Level.GetBlockState(gauge.Pos);
        if (breakProgress >= 0 || state.GetBlock() is not FactoryGaugeBlock)
            return;
        GaugeFrame frame = GaugeFrame.Of(state);
        bool isDetailed = IsWithin(x, y, z, DetailRange);
        BindTexture(Textures.BlocksLocation);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x + Middle, (float)y + Middle, (float)z + Middle);
        GlStateManager.Rotatef(frame.Yaw, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(frame.Tilt, 1.0f, 0.0f, 0.0f);
        GlStateManager.Rotatef(HalfTurn, 0.0f, 1.0f, 0.0f);
        for (int slot = 0; slot < GaugeSlots.Count; slot++)
            if (gauge.GetPanel(slot) is { } panel)
                DrawPanel(panel, frame, isDetailed, a);
        GlStateManager.PopMatrix();
        if (!isDetailed)
            return;
        for (int slot = 0; slot < GaugeSlots.Count; slot++)
            if (gauge.GetPanel(slot) is { Item: var item } && !item.IsEmpty())
                FilterPainter.Draw(item, MakeSlot(frame, slot), (float)x, (float)y, (float)z);
        if (IsWithin(x, y, z, LabelRange) && FindAimed(gauge) is { } aimed)
            GaugeLabel.Draw(_dispatcher.Font, aimed, MakeSlot(frame, aimed.Slot), (float)x, (float)y, (float)z);
    }

    private static bool IsWithin(double x, double y, double z, float range)
    {
        return (x + Middle) * (x + Middle) + (y + Middle) * (y + Middle) + (z + Middle) * (z + Middle) <
               range * range;
    }

    private static FilterSlot MakeSlot(GaugeFrame frame, int slot)
    {
        return FilterSlot.At(GaugeSlots.FindMiddle(frame, slot), frame.Yaw + HalfTurn, HalfTurn / 2.0f - frame.Tilt);
    }

    private static void DrawPanel(GaugePanel panel, GaugeFrame frame, bool isDetailed, float partialTicks)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(GaugeSlots.OffsetX(panel.Slot) * GaugeSlots.Spacing, 0.0f,
            GaugeSlots.OffsetZ(panel.Slot) * GaugeSlots.Spacing);
        GaugeParts.GetPanel(panel).DrawHere(Direction.UP);
        if (isDetailed)
        {
            GaugeWires.Draw(panel, frame, partialTicks);
            if (panel.IsActive)
                GaugeLight.Draw(panel, partialTicks);
        }

        GlStateManager.PopMatrix();
    }

    private GaugePanel FindAimed(FactoryGaugeBlockEntity gauge)
    {
        HitResult hit = _dispatcher.CameraHitResult;
        if (hit is not { Type: HitResultType.Block } || hit.AsBlockPos != gauge.Pos)
            return null;
        return gauge.GetPanel(gauge.FindSlot((float)(hit.Location.X - gauge.Pos.X),
            (float)(hit.Location.Y - gauge.Pos.Y), (float)(hit.Location.Z - gauge.Pos.Z)));
    }
}
