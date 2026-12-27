using ArcCreate.Settings;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Gui;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal static class NumberPainter
{
    private const float Scale = 1.0f / 32.0f;
    private const float Raise = 3.0f / 64.0f;
    private const float HalfTurn = 180.0f;
    private const int HalfLine = 4;
    private const int Colour = unchecked((int)0xfffbdc7d);

    internal static void Draw(BlockEntityRenderDispatcher dispatcher, BlockEntity entity, float x, float y, float z)
    {
        HitResult hit = dispatcher.CameraHitResult;
        if (entity is not INumbered numbered || hit is not { Type: HitResultType.Block } ||
            hit.AsBlockPos != entity.GetBlockPos() || numbered.FindNumberSlot(hit.Direction) is not { } slot)
            return;
        string text = numbered.Number.Text;
        Font font = dispatcher.Font;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + slot.X, y + slot.Y, z + slot.Z);
        GlStateManager.Rotatef(slot.Yaw, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(slot.Pitch, 1.0f, 0.0f, 0.0f);
        GlStateManager.Rotatef(HalfTurn, 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(0.0f, 0.0f, Raise);
        GlStateManager.Scalef(Scale, -Scale, Scale);
        GlStateManager.DisableLighting();
        font.DrawShadow(text, -font.Width(text) / 2, -HalfLine, Colour);
        GlStateManager.EnableLighting();
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.PopMatrix();
    }
}
