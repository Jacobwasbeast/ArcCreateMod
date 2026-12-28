using System;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Connected;

internal class SheetJoining : TextureJoining
{
    private readonly JoinedSheet[][] _looks;
    private readonly JoinedSheet[] _sides;
    private readonly JoinedSheet _ends;

    internal SheetJoining(JoinedSheet all) : this(all, all)
    {
    }

    internal SheetJoining(JoinedSheet sides, JoinedSheet ends)
    {
        _sides = new[] { sides };
        _ends = ends;
        _looks = new[] { ends == null || ends == sides ? _sides : new[] { sides, ends } };
    }

    internal SheetJoining(JoinedSheet[] sideLooks)
    {
        _sides = sideLooks;
        _looks = Array.ConvertAll(sideLooks, sheet => new[] { sheet });
    }

    internal override int Looks => _looks.Length;

    internal override ReadOnlySpan<JoinedSheet> GetSheets(int look) => _looks[look];

    internal override bool Covers(JoinedSheet sheet, BlockState state, Direction face)
    {
        return IsEnd(state, face) ? sheet == _ends : Array.IndexOf(_sides, sheet) >= 0;
    }

    protected virtual bool IsEnd(BlockState state, Direction face) => face.Axis == DirectionAxis.Y;
}
