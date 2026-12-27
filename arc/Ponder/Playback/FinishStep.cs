namespace ArcCreate.Ponder.Playback;

internal sealed class FinishStep : SceneStep
{
    internal override void Schedule(SceneTimeline timeline) => timeline.MarkFinish();

    internal override bool Tick(SceneStage stage) => true;
}
