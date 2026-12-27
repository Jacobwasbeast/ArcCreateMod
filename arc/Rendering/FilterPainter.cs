using ArcCreate.Logistics.Filters;
using ArcCreate.Settings.Client;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Rendering;

internal static class FilterPainter
{
    private const float SlotScale = 0.5f;
    private const float Raise = 1.0f / 64.0f;
    private const float FlatScale = 0.5f;
    private const float FlatDepth = -0.15f;

    internal static bool IsSeen(double x, double y, double z)
    {
        x += 0.5;
        y += 0.5;
        z += 0.5;
        int range = ClientOptions.FilterDistance;
        return x * x + y * y + z * z < range * range;
    }

    internal static void DrawSides(IFiltered filtered, float x, float y, float z)
    {
        if (!IsSeen(x, y, z))
            return;
        for (int i = 0; i < Direction.Values.Count; i++)
            DrawSide(filtered, Direction.Values[i], x, y, z);
    }

    internal static void DrawSide(IFiltered filtered, Direction side, float x, float y, float z)
    {
        if (filtered.FindFilterSlot(side) is { } slot && filtered.FindFilter(side).Item is var item && !item.IsEmpty())
            Draw(item, slot, x, y, z);
    }

    internal static void Draw(ItemInstance item, FilterSlot slot, float x, float y, float z)
    {
        bool solid = BeltItemPainter.IsSolid(item);
        float scale = SlotScale * ((solid ? 1.0f : FlatScale) + Raise);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + slot.X, y + slot.Y, z + slot.Z);
        GlStateManager.Rotatef(slot.Yaw, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(slot.Pitch, 1.0f, 0.0f, 0.0f);
        GlStateManager.Scalef(scale, scale, scale);
        if (!solid)
            GlStateManager.Translatef(0.0f, 0.0f, FlatDepth);
        Minecraft.GetInstance().ItemRenderer.RenderStatic(item, null, TransformType.Fixed, 1.0f, false, null);
        GlStateManager.PopMatrix();
    }
}
