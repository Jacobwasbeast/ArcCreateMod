namespace ArcCreate.Ponder.Playback;

internal abstract class TimedStep : SceneStep
{
    private bool _hasStarted;

    protected TimedStep(int ticks)
    {
        Ticks = ticks;
        Left = ticks;
    }

    protected int Ticks { get; }
    protected int Left { get; private set; }

    internal override bool Tick(SceneStage stage)
    {
        if (!_hasStarted)
        {
            _hasStarted = true;
            Start(stage);
        }

        if (Left > 0)
            Left--;
        Advance(stage);
        return Left == 0;
    }

    protected virtual void Start(SceneStage stage)
    {
    }

    protected abstract void Advance(SceneStage stage);
}
