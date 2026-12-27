using ArcCreate.Machines;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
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
    private const float Jitter = 1.0f / 16.0f;
    private const float ItemScale = 0.5f;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var basin = (BasinBlockEntity)blockEntity;
        MachineInventory items = basin.Inventory;
        int stacks = 0;
        for (uint slot = 0; slot < items.GetContainerSize(); slot++)
            if (!items.GetItem(slot).IsEmpty())
                stacks++;
        if (stacks == 0 || breakProgress >= 0)
            return;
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
            GlStateManager.Rotatef(part * stacks--, 0.0f, 1.0f, 0.0f);
            GlStateManager.Translatef(radius, ItemHeight, 0.0f);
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

    private static float NextJitter(ref uint seed)
    {
        seed = seed * 1664525u + 1013904223u;
        return ((seed >> 16) / 65535.0f - 0.5f) * 2.0f * Jitter;
    }
}
