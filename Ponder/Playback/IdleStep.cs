namespace ArcCreate.Ponder.Playback;

internal sealed class IdleStep : SceneStep
{
    private readonly int _ticks;
    private int _left;

    internal IdleStep(int ticks)
    {
        _ticks = ticks;
        _left = ticks;
    }

    internal override bool IsBlocking => true;

    internal override void Schedule(SceneTimeline timeline) => timeline.Extend(_ticks);

    internal override bool Tick(SceneStage stage)
    {
        if (_left > 0)
            _left--;
        return _left == 0;
    }
}
