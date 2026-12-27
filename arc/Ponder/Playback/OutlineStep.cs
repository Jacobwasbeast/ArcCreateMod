using System;

namespace ArcCreate.Ponder.Playback;

internal sealed class OutlineStep : TimedStep
{
    private readonly Action<SceneStage> _show;

    internal OutlineStep(int ticks, Action<SceneStage> show) : base(ticks)
    {
        _show = show;
    }

    protected override void Advance(SceneStage stage) => _show(stage);
}
