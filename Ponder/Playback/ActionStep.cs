using System;

namespace ArcCreate.Ponder.Playback;

internal sealed class ActionStep : SceneStep
{
    private readonly Action<SceneStage> _run;

    internal ActionStep(Action<SceneStage> run)
    {
        _run = run;
    }

    internal override bool Tick(SceneStage stage)
    {
        _run(stage);
        return true;
    }
}
