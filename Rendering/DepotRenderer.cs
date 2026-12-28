using System;
using ArcCreate.Belts;
using ArcCreate.Logistics.Depots;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Items;

namespace ArcCreate.Rendering;

internal sealed class DepotRenderer : BlockEntityRenderer
{
    private const float RingRadius = 0.35f;
    private const float QuarterTurn = 90.0f;
    private const float FullTurn = 360.0f;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        if (breakProgress >= 0)
            return;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        DrawItems(((IDepot)blockEntity).Items, ((float)x, (float)y, (float)z), a);
        GlStateManager.PopMatrix();
    }

    internal static void DrawItems(DepotItems depot, (float X, float Y, float Z) origin, float a)
    {
        foreach (BeltItem item in depot.Incoming)
            DrawSliding(item, origin, a);
        if (depot.Item is { } held)
            DrawSliding(held, origin, a);
        uint first = (uint)depot.Container.InputCount;
        uint count = depot.Container.GetContainerSize() - first;
        for (uint i = 0; i < count; i++)
            if (depot.Container.GetItem(first + i) is { } stack && !stack.IsEmpty())
                DrawOutput(stack, origin, i, count);
    }

    private static void DrawSliding(BeltItem item, (float X, float Y, float Z) origin, float a)
    {
        float position = item.LastPosition + (item.Position - item.LastPosition) * a;
        Draw(item.Stack, item.Angle, BeltItemPainter.PlaceOnBlock(item, (0.0f, 0.0f, 0.0f), position, a), origin);
    }

    private static void DrawOutput(ItemInstance stack, (float X, float Y, float Z) origin, uint index, uint count)
    {
        (float sin, float cos) = MathF.SinCos(MathF.Tau * index / count);
        uint seed = index + 1;
        float angle = Jitter.Next(ref seed) * FullTurn;
        if (BeltItem.IsUpright(stack))
            angle += QuarterTurn;
        Draw(stack, (int)angle, (0.5f + cos * RingRadius, BeltItemPainter.Height, 0.5f - sin * RingRadius), origin);
    }

    private static void Draw(ItemInstance stack, int angle, (float X, float Y, float Z) at,
        (float X, float Y, float Z) origin)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(at.X, at.Y, at.Z);
        BeltItemPainter.DrawStack(stack, angle, origin.X + at.X, origin.Y + at.Y, origin.Z + at.Z);
        GlStateManager.PopMatrix();
    }
}
