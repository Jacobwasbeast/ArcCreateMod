using ArcCreate.Decoration.Displays;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Gui;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class DisplayBoardRenderer : KineticRenderer
{
    private const int SourceAlpha = 4;
    private const int OneMinusSourceAlpha = 5;
    private const int DefaultColor = 0xD3C6BA;
    private const int Alpha = 217;
    private const int OwnSheet = -1;
    private const float DimShare = 0.25f;
    private const float Scale = 1.0f / 32.0f;
    private const float Depth = 5.0f / 16.0f + Scale / 2.0f;
    private const float LetterWidth = 7.0f;
    private const float LineHeight = 16.0f;
    private const float TopMargin = 4.5f;
    private const float HalfBlock = 16.0f;

    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        var board = (DisplayBoardBlockEntity)entity;
        Direction facing = HorizontalKineticBlock.FacingOf(state);
        SpinningParts.CogwheelRim.Draw(x, y, z, AxisMath.Positive(facing.Axis), facing.Axis,
            Turned(entity.Speed, partialTicks) + GetOffset(facing.Axis, entity.Pos));
        if (!board.IsController)
            return;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + 0.5f, y + 0.5f, z + 0.5f);
        GlStateManager.Rotatef(-facing.ToYRot(), 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(-0.5f, 0.5f, Depth);
        GlStateManager.Scalef(Scale, -Scale, Scale);
        DrawLines(board, RotationClock.GetTime(partialTicks));
        GlStateManager.PopMatrix();
    }

    private void DrawLines(DisplayBoardBlockEntity board, double time)
    {
        Font font = GetFont();
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        GlStateManager.DisableLighting();
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(SourceAlpha, OneMinusSourceAlpha);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        font.BindTexture();
        font.BoundTexture = OwnSheet;
        builder.Begin();
        for (int i = 0; i < board.Lines.Length; i++)
        {
            DisplayLine line = board.Lines[i];
            int color = line.Color == null ? DefaultColor : NixieGlow.Get(line.Color).Bright;
            float left = board.Width * HalfBlock - (line.Length * LetterWidth + 1.0f) / 2.0f + 1.0f;
            for (int at = 0; at < line.Length; at++)
            {
                char letter = line.GetLetter(at, board.IsRunning ? time : 0.0, !board.IsRunning);
                if (letter != ' ')
                    DrawLetter(font, builder, letter, line.IsSpinning(at) ? NixieGlow.Mix(color, 0, DimShare) : color,
                        left + at * LetterWidth, TopMargin + i * LineHeight);
            }
        }

        builder.End();
        GlStateManager.DisableBlend();
        GlStateManager.EnableLighting();
    }

    private static void DrawLetter(Font font, BufferBuilder builder, char letter, int color, float x, float y)
    {
        int page = font.HasUnicodeGlyph(letter) ? font.UnicodePage(letter >> 8) : OwnSheet;
        font.UseTexture(builder, page < 0 ? OwnSheet : page, true, color, Alpha);
        builder.SetColor(color, Alpha);
        font.Y = y;
        if (page >= 0)
        {
            font.X = x + (LetterWidth - font.UnicodeAdvance(letter)) / 2.0f;
            font.RenderUnicode(letter, builder, 0.0f);
            return;
        }

        int mapped = font.CharacterExists(letter) ? font.MapCharacter(letter) : 0;
        font.X = x + (LetterWidth - font.CharWidths[mapped]) / 2.0f;
        font.RenderCharacter((char)mapped, builder);
    }
}
