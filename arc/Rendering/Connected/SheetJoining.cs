using System;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Connected;

internal class SheetJoining : TextureJoining
{
    private readonly JoinedSheet[] _sheets;
    private readonly JoinedSheet _sides;
    private readonly JoinedSheet _ends;

    internal SheetJoining(JoinedSheet all) : this(all, all)
    {
    }

    internal SheetJoining(JoinedSheet sides, JoinedSheet ends)
    {
        _sides = sides;
        _ends = ends;
        _sheets = ends == null || ends == sides ? new[] { sides } : new[] { sides, ends };
    }

    internal override ReadOnlySpan<JoinedSheet> GetSheets(int look) => _sheets;

    internal override bool Covers(JoinedSheet sheet, BlockState state, Direction face)
    {
        return sheet == (IsEnd(state, face) ? _ends : _sides);
    }

    protected virtual bool IsEnd(BlockState state, Direction face) => face.Axis == DirectionAxis.Y;
}
