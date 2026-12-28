namespace ArcCreate.Ponder.Playback;

internal sealed class KeyframeStep : SceneStep
{
    private readonly int _delay;

    internal KeyframeStep(int delay)
    {
        _delay = delay;
    }

    internal override void Schedule(SceneTimeline timeline) => timeline.MarkKeyframe(_delay);

    internal override bool Tick(SceneStage stage) => true;
}
