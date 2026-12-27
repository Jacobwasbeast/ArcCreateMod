using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal readonly struct JoinedFace
{
    private const int Columns = 8;
    private readonly BlockModelContext _context;
    private readonly object _controller;
    private readonly BlockPos _up;
    private readonly BlockPos _right;

    internal JoinedFace(BlockModelContext context, Direction face, bool isReversed)
    {
        Direction up = face.Axis == DirectionAxis.Y ? Direction.North : Direction.UP;
        Direction right = face.Axis == DirectionAxis.X ? Direction.South : Direction.West;
        if (face == Direction.UP || face == Direction.South || face == Direction.East)
            right = right.GetOpposite();
        if (face == Direction.Down)
        {
            up = up.GetOpposite();
            right = right.GetOpposite();
        }

        _context = context;
        _controller = BlockEntityRenderData.Get(context.View, context.Pos);
        _up = BlockPos.Zero.Relative(isReversed ? up.GetOpposite() : up);
        _right = BlockPos.Zero.Relative(isReversed ? right.GetOpposite() : right);
    }

    internal int GetVerticalTile() => (IsJoined(0, 1) ? 1 : 0) + (IsJoined(0, -1) ? 2 : 0);

    internal int GetHorizontalTile()
    {
        bool left = IsJoined(-1, 0);
        if (!IsJoined(1, 0))
            return left ? 3 : 0;
        return left ? 1 : 2;
    }

    internal int GetFullTile()
    {
        bool up = IsJoined(0, 1);
        bool down = IsJoined(0, -1);
        bool left = IsJoined(-1, 0);
        bool right = IsJoined(1, 0);
        bool upLeft = up && left && IsJoined(-1, 1);
        bool upRight = up && right && IsJoined(1, 1);
        bool downLeft = down && left && IsJoined(-1, -1);
        bool downRight = down && right && IsJoined(1, -1);
        int column = (up ? 1 : 0) + (down ? 2 : 0);
        int row = (left ? 1 : 0) + (right ? 2 : 0);
        int borders = (up ? 0 : 1) + (down ? 0 : 1) + (left ? 0 : 1) + (right ? 0 : 1);
        if (borders == 0)
        {
            column += (upRight ? 1 : 0) + (upLeft ? 2 : 0);
            row += (downRight ? 2 : 0) + (downLeft ? 1 : 0);
        }
        else if (borders == 1 && (upLeft || upRight || downLeft || downRight))
        {
            row = !right ? 4 : !left ? 5 : !down ? 6 : 7;
            bool first = !right ? downLeft : !left ? downRight : !down ? upLeft : downLeft;
            bool second = !right ? upLeft : !left ? upRight : !down ? upRight : downRight;
            column = -1 + (first ? 1 : 0) + (second ? 2 : 0);
        }
        else if (borders == 2 && (upLeft || upRight || downLeft || downRight))
        {
            column += 3;
        }

        return column + row * Columns;
    }

    private bool IsJoined(int right, int up)
    {
        BlockPos pos = _context.Pos + new BlockPos(_right.X * right + _up.X * up, _right.Y * right + _up.Y * up,
            _right.Z * right + _up.Z * up);
        return _controller != null && _controller.Equals(BlockEntityRenderData.Get(_context.View, pos));
    }
}
