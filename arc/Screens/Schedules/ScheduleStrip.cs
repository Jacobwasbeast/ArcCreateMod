using ArcCreate.Screens.Boards;
using ConsolesForever.Client.Gui.Components;

namespace ArcCreate.Screens.Schedules;

internal static class ScheduleStrip
{
    internal const float Width = 34.0f;
    private const string Sheet = "schedule";
    private const int PieceV = 239;
    private const int PieceWidth = 11;
    private const int PieceHeight = 16;
    private const int LineU = 5;
    private const int LineV = 237;
    private const int LineWidth = 3;
    private const int PointerU = 185;
    private const int PointerWidth = 21;
    private const float PieceX = 21.0f;
    private const float LineX = PieceX + 4.0f;

    private static readonly int[] s_pieces = { 1, 12, 23, 34, 209 };

    internal static void Draw(MenuPainter painter, StripPiece piece, float x, float y, float height)
    {
        float top = y + (height - PieceHeight) / 2.0f;
        if (piece != StripPiece.Dots)
            GuiSheets.Stretch(painter, Sheet, LineU, LineV, LineWidth, 1, x + LineX, y,
                piece == StripPiece.End ? height / 2.0f : height);
        GuiSheets.Draw(painter, Sheet, s_pieces[(int)piece], PieceV, PieceWidth, PieceHeight, x + PieceX, top);
    }

    internal static void DrawPointer(MenuPainter painter, float x, float y, float height)
    {
        GuiSheets.Draw(painter, Sheet, PointerU, PieceV, PointerWidth, PieceHeight, x,
            y + (height - PieceHeight) / 2.0f);
    }
}
