using System;
using ArcCreate.Kinetics;
using ArcCreate.Machines;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Items;

namespace ArcCreate.Rendering;

internal sealed class BasinRenderer : BlockEntityRenderer
{
    private const float Floor = 0.2f;
    private const float ItemHeight = 0.125f;
    private const float RingRadius = 0.125f;
    private const float FullTurn = 360.0f;
    private const float Yaw = 35.0f;
    private const float Tilt = 65.0f;
    private const int PerCopy = 8;
    private const float Spread = 1.0f / 16.0f;
    private const float ItemScale = 0.5f;
    private const float Rim = 2.0f / 16.0f;
    private const float Room = 12.0f / 16.0f;
    private const float FullCells = 2.0f;
    private const float Visible = 1.0f / 1000.0f;
    private const float SurfaceDrop = 0.3f;
    private const float HighestItem = 0.6f;
    private const double BobTicks = 12.0;
    private const float BobRise = 1.5f;
    private const float BobHeight = 1.0f / 32.0f;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var basin = (BasinBlockEntity)blockEntity;
        if (breakProgress >= 0)
            return;
        FilterPainter.DrawSides(basin, (float)x, (float)y, (float)z);
        float surface = DrawFluids(basin, x, y, z, a);
        MachineInventory items = basin.Inventory;
        int stacks = 0;
        for (uint slot = 0; slot < items.GetContainerSize(); slot++)
            if (!items.GetItem(slot).IsEmpty())
                stacks++;
        if (stacks == 0)
            return;
        float height = Math.Clamp(surface - SurfaceDrop, ItemHeight, HighestItem);
        double time = RotationClock.GetTime(a) / BobTicks;
        float radius = stacks == 1 ? 0.0f : RingRadius;
        float part = FullTurn / stacks;
        uint seed = (uint)basin.Pos.GetHashCode();
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x + 0.5f, (float)y + Floor, (float)z + 0.5f);
        GlStateManager.Rotatef(basin.GetTurn(a), 0.0f, 1.0f, 0.0f);
        for (uint slot = 0; slot < items.GetContainerSize(); slot++)
        {
            ItemInstance stack = items.GetItem(slot);
            if (stack.IsEmpty())
                continue;
            GlStateManager.PushMatrix();
            float angle = part * stacks--;
            float bob = surface > 0.0f ? ((float)Math.Sin(time + angle) + BobRise) * BobHeight : 0.0f;
            GlStateManager.Rotatef(angle, 0.0f, 1.0f, 0.0f);
            GlStateManager.Translatef(radius, height + bob, 0.0f);
            GlStateManager.Rotatef(Yaw, 0.0f, 1.0f, 0.0f);
            GlStateManager.Rotatef(Tilt, 1.0f, 0.0f, 0.0f);
            for (int i = 0; i <= stack.GetCount() / PerCopy; i++)
            {
                GlStateManager.PushMatrix();
                GlStateManager.Translatef(NextJitter(ref seed), NextJitter(ref seed), NextJitter(ref seed));
                GlStateManager.Scalef(ItemScale, ItemScale, ItemScale);
                Minecraft.GetInstance().ItemRenderer.RenderStatic(stack, null, TransformType.Fixed, 1.0f, false,
                    null);
                GlStateManager.PopMatrix();
            }

            GlStateManager.PopMatrix();
        }

        GlStateManager.PopMatrix();
    }

    private float DrawFluids(BasinBlockEntity basin, double x, double y, double z, float partialTicks)
    {
        BasinFluids fluids = basin.Fluids;
        if (fluids.IsEmpty)
            return 0.0f;
        float total = 0.0f;
        for (int i = 0; i < fluids.Cells.Length; i++)
            total += GetShown(fluids, i, partialTicks);
        if (total < Visible)
            return 0.0f;
        float empty = 1.0f - Math.Min(total / FullCells, 1.0f);
        float surface = Rim + Room * (1.0f - empty * empty);
        BindTexture(Textures.BlocksLocation);
        FluidBox.Begin();
        float from = Rim;
        for (int i = 0; i < fluids.Cells.Length; i++)
        {
            float shown = GetShown(fluids, i, partialTicks);
            if (shown < Visible)
                continue;
            float to = from + shown / total * Room;
            FluidBox.Draw(fluids.Cells[i].Resource, basin.Level, basin.Pos, ((float)x, (float)y, (float)z),
                (from, Rim, Rim), (to, surface, Rim + Room));
            from = to;
        }

        FluidBox.End();
        return surface;
    }

    private static float GetShown(BasinFluids fluids, int cell, float partialTicks)
    {
        return fluids.Cells[cell].IsEmpty ? 0.0f : fluids.GetShown(cell, partialTicks);
    }

    private static float NextJitter(ref uint seed)
    {
        return (Jitter.Next(ref seed) - 0.5f) * 2.0f * Spread;
    }
}
