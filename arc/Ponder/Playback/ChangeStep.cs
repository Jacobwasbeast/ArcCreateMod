using System;
using ArcCreate.Contraptions.Geometry;

namespace ArcCreate.Ponder.Playback;

internal sealed class ChangeStep : TimedStep
{
    private readonly Vector3d _change;
    private readonly Func<Vector3d> _get;
    private readonly Action<Vector3d, bool> _set;
    private Vector3d _goal;

    internal ChangeStep(Vector3d change, int ticks, Func<Vector3d> get, Action<Vector3d, bool> set) : base(ticks)
    {
        _change = change;
        _get = get;
        _set = set;
    }

    protected override void Start(SceneStage stage) => _goal = _get() + _change;

    protected override void Advance(SceneStage stage)
    {
        if (Left == 0)
            _set(_goal, Ticks == 0);
        else
            _set(_get() + _change * (1.0 / Ticks), false);
    }
}
