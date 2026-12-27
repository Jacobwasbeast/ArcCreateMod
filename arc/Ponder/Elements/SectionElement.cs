using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Levels;
using ArcCreate.Ponder.Playback;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Elements;

internal sealed class SectionElement : SceneElement
{
    private readonly List<BlockPos> _ticking = new();
    private Eased _offset;
    private Eased _turn;
    private Vector3d? _pivot;

    internal SectionElement(Selection selection)
    {
        Selection = selection;
    }

    internal Selection Selection { get; private set; }
    internal Eased Offset => _offset;
    internal Eased Turn => _turn;
    internal Vector3d Pivot => _pivot ?? Selection.Centre;
    internal Vector3d? Anchor { get; set; }

    internal void Select(Selection selection) => Selection = selection;

    internal void Add(Selection selection) => Selection = Selection.Add(selection);

    internal void Erase(Selection selection) => Selection = Selection.Subtract(selection);

    internal void TurnAround(Vector3d pivot) => _pivot = pivot;

    internal void MoveTo(Vector3d offset, bool isAtOnce)
    {
        if (isAtOnce)
            _offset.Jump(offset);
        else
            _offset.Move(offset);
    }

    internal void TurnTo(Vector3d turn, bool isAtOnce)
    {
        if (isAtOnce)
            _turn.Jump(turn);
        else
            _turn.Move(turn);
    }

    internal void MergeInto(SectionElement other)
    {
        IsVisible = false;
        if (other.Selection.IsEmpty)
        {
            other.Select(Selection);
            other._offset = _offset;
            other._turn = _turn;
            other._pivot ??= _pivot;
            return;
        }

        other.Add(Selection);
    }

    internal override void Tick(SceneStage stage)
    {
        base.Tick(stage);
        _offset.Remember();
        _turn.Remember();
        if (!IsVisible)
            return;
        SceneWorld world = stage.World;
        _ticking.Clear();
        foreach (BlockPos pos in world.Stage.Machines.Keys)
            if (Selection.Contains(pos))
                _ticking.Add(pos);
        foreach (BlockPos pos in _ticking)
            world.Tick(pos);
    }
}
