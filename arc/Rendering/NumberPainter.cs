using ArcCreate.Settings;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Gui;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal static class NumberPainter
{
    private const int HalfLine = 4;
    private const float ItemTextScale = 0.75f;
    private const float CornerX = 5.25f;
    private const float CornerY = 2.5f;
    private const int Colour = unchecked((int)0xfffbdc7d);
    private const int SourceAlpha = 4;
    private const int OneMinusSourceAlpha = 5;
    private const float IconSize = 16.0f;
    private const float IconsPerRow = 16.0f;

    private static readonly StandaloneTexture s_icons = new("gui/icons");

    internal static void Draw(BlockEntityRenderDispatcher dispatcher, BlockEntity entity, float x, float y, float z)
    {
        HitResult hit = dispatcher.CameraHitResult;
        if (entity is not INumbered numbered || hit is not { Type: HitResultType.Block } ||
            hit.AsBlockPos != entity.GetBlockPos() || !BlockNumbers.CanSee(dispatcher.Camera, numbered) ||
            numbered.FindNumberSlot(hit.Direction) is not { } slot)
            return;
        BlockLight.Use(dispatcher.Level, entity.GetBlockPos().Relative(hit.Direction));
        SlotCanvas.Open(slot, x, y, z);
        if (numbered.Number.Option is { } option)
            DrawIcon(option);
        else
            DrawText(dispatcher.Font, numbered.Number.Text,
                numbered is INumberedFilter filtered && !filtered.FindFilter(hit.Direction).Item.IsEmpty());
        SlotCanvas.Close();
        BlockLight.Use(dispatcher.Level, entity.GetBlockPos());
    }

    private static void DrawText(Font font, string text, bool isOnItem)
    {
        if (isOnItem)
        {
            GlStateManager.Translatef(CornerX - font.Width(text) / 2.0f, CornerY, SlotCanvas.AboveItem);
            GlStateManager.Scalef(ItemTextScale, ItemTextScale, ItemTextScale);
            font.DrawShadow(text, 0, 0, Colour);
            return;
        }

        font.DrawShadow(text, -font.Width(text) / 2, -HalfLine, Colour);
    }

    private static void DrawIcon(NumberOption option)
    {
        float u = option.IconColumn / IconsPerRow;
        float v = option.IconRow / IconsPerRow;
        s_icons.Bind();
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(SourceAlpha, OneMinusSourceAlpha);
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        builder.Begin();
        builder.SetColor(Colour);
        builder.VertexUV(-IconSize / 2.0f, IconSize / 2.0f, 0.0f, u, v + 1.0f / IconsPerRow);
        builder.VertexUV(IconSize / 2.0f, IconSize / 2.0f, 0.0f, u + 1.0f / IconsPerRow, v + 1.0f / IconsPerRow);
        builder.VertexUV(IconSize / 2.0f, -IconSize / 2.0f, 0.0f, u + 1.0f / IconsPerRow, v);
        builder.VertexUV(-IconSize / 2.0f, -IconSize / 2.0f, 0.0f, u, v);
        builder.End();
        GlStateManager.DisableBlend();
    }
}
