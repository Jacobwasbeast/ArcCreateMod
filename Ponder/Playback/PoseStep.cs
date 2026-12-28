using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Playback;

internal sealed class PoseStep : TimedStep
{
    private readonly BlockPos _pos;
    private readonly float _change;
    private ScenePose _pose;
    private float _goal;

    internal PoseStep(BlockPos pos, float change, int ticks) : base(ticks)
    {
        _pos = pos;
        _change = change;
    }

    protected override void Start(SceneStage stage)
    {
        _pose = stage.GetPose(_pos);
        _goal = _pose.Value + _change;
    }

    protected override void Advance(SceneStage stage) => _pose.Set(Left == 0 ? _goal : _pose.Value + _change / Ticks);
}
