using ArcCreate.Logistics.Filters;
using ConsolesForever.Client.Renderer.State;

namespace ArcCreate.Rendering;

internal static class SlotCanvas
{
    internal const float AboveItem = ItemRaise / Scale;
    private const float Scale = 1.0f / 32.0f;
    private const float Raise = 3.0f / 64.0f;
    private const float ItemRaise = 1.0f / 8.0f;
    private const float HalfTurn = 180.0f;

    internal static void Open(FilterSlot slot, float x, float y, float z)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + slot.X, y + slot.Y, z + slot.Z);
        GlStateManager.Rotatef(slot.Yaw, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(slot.Pitch, 1.0f, 0.0f, 0.0f);
        GlStateManager.Rotatef(HalfTurn, 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(0.0f, 0.0f, Raise);
        GlStateManager.Scalef(Scale, -Scale, Scale);
        GlStateManager.DisableLighting();
    }

    internal static void Close()
    {
        GlStateManager.EnableLighting();
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.PopMatrix();
    }
}
