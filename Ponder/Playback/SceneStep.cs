namespace ArcCreate.Ponder.Playback;

internal abstract class SceneStep
{
    internal virtual bool IsBlocking => false;

    internal virtual void Schedule(SceneTimeline timeline)
    {
    }

    internal abstract bool Tick(SceneStage stage);
}
