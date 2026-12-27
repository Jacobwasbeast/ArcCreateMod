using System;
using ArcCreate.Decoration.Displays;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Gui;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Items;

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
    private const float WideLetterWidth = 9.0f;
    private const float WideGap = 8.0f;
    private const float NarrowGap = 1.0f;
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
            float x = board.Width * HalfBlock - GetWidth(line) / 2.0f + 1.0f;
            foreach (BoardSection section in line.Sections)
            {
                DrawSection(font, builder, board, section, i, x, time);
                x += section.Length * LetterWidth + GetGap(section);
            }
        }

        builder.End();
        GlStateManager.DisableBlend();
        GlStateManager.EnableLighting();
    }

    private static float GetWidth(DisplayLine line)
    {
        float width = 0.0f;
        foreach (BoardSection section in line.Sections)
            width += section.Length * LetterWidth + GetGap(section);
        return width;
    }

    private static float GetGap(BoardSection section) => section.Style.HasGap ? WideGap : NarrowGap;

    private static void DrawSection(Font font, BufferBuilder builder, DisplayBoardBlockEntity board,
        BoardSection section, int line, float x, double time)
    {
        DyeColor dye = board.Lines[line].Color;
        int color = dye == null ? DefaultColor : NixieGlow.Get(dye).Bright;
        float room = section.Style.IsWide ? WideLetterWidth : LetterWidth;
        for (int at = 0; at < section.Length; at++)
        {
            char letter = section.GetLetter(at, line, board.IsRunning ? time : 0.0, !board.IsRunning);
            if (section.Style.IsWhole)
                room = GetAdvance(font, letter);
            if (letter != ' ')
                DrawLetter(font, builder, letter,
                    section.IsSpinning(at) ? NixieGlow.Mix(color, 0, DimShare) : color, x,
                    TopMargin + line * LineHeight, room);
            x += room;
        }
    }

    private static void DrawLetter(Font font, BufferBuilder builder, char letter, int color, float x, float y,
        float room)
    {
        int page = FindPage(font, letter);
        font.UseTexture(builder, page, true, color, Alpha);
        builder.SetColor(color, Alpha);
        font.X = x + (room - GetAdvance(font, letter)) / 2.0f;
        font.Y = y;
        if (page == OwnSheet)
            font.RenderCharacter((char)FindCharacter(font, letter), builder);
        else
            font.RenderUnicode(letter, builder, 0.0f);
    }

    private static float GetAdvance(Font font, char letter)
    {
        return FindPage(font, letter) == OwnSheet
            ? font.CharWidths[FindCharacter(font, letter)]
            : font.UnicodeAdvance(letter);
    }

    private static int FindPage(Font font, char letter)
    {
        return font.HasUnicodeGlyph(letter) ? Math.Max(font.UnicodePage(letter >> 8), OwnSheet) : OwnSheet;
    }

    private static int FindCharacter(Font font, char letter)
    {
        return font.CharacterExists(letter) ? font.MapCharacter(letter) : 0;
    }
}
