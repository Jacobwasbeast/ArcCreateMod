using System.Collections.Generic;

namespace ArcCreate.Ponder.Playback;

internal sealed class SceneTimeline
{
    private readonly List<SceneStep> _steps = new();
    private readonly List<SceneStep> _waiting = new();
    private readonly List<int> _keyframes = new();
    private bool _stopsCounting;
    private bool _hasStarted;

    internal int Length { get; private set; }
    internal int Time { get; private set; }
    internal bool IsFinished => _waiting.Count == 0 && _hasStarted;
    internal IReadOnlyList<int> Keyframes => _keyframes;

    internal void Add(SceneStep step)
    {
        _steps.Add(step);
        step.Schedule(this);
    }

    internal void Extend(int ticks)
    {
        if (!_stopsCounting)
            Length += ticks;
    }

    internal void MarkKeyframe(int delay)
    {
        if (!_stopsCounting)
            _keyframes.Add(Length + delay);
    }

    internal void MarkFinish() => _stopsCounting = true;

    internal void Tick(SceneStage stage)
    {
        if (!_hasStarted)
        {
            _hasStarted = true;
            _waiting.AddRange(_steps);
        }

        if (Time < Length)
            Time++;
        for (int i = 0; i < _waiting.Count;)
        {
            SceneStep step = _waiting[i];
            bool isDone = step.Tick(stage);
            if (isDone)
                _waiting.RemoveAt(i);
            else
                i++;
            if (step.IsBlocking)
                break;
        }
    }
}
