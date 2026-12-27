namespace ArcCreate.Screens.Boards;

internal readonly record struct BoardCell(int Kind, int Index, float X, float Y, float Width, float Height)
{
    internal float Right => X + Width;
    internal float Bottom => Y + Height;
    internal float MiddleX => X + Width / 2.0f;
    internal float MiddleY => Y + Height / 2.0f;

    internal bool Contains(float x, float y) => x >= X && x < Right && y >= Y && y < Bottom;

    internal bool Is(int kind, int index) => Kind == kind && Index == index;
}
