using System;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;

namespace ArcCreate.Ponder.Playback;

internal sealed class WindowStep : TimedStep
{
    private const int FadeTicks = 5;

    private readonly WindowElement _window;
    private readonly Selection _outlined;

    internal WindowStep(WindowElement window, int ticks, Selection outlined = null) : base(ticks + 2 * FadeTicks)
    {
        _window = window;
        _outlined = outlined;
    }

    protected override void Start(SceneStage stage)
    {
        _window.IsVisible = true;
        stage.Windows.Add(_window);
    }

    protected override void Advance(SceneStage stage)
    {
        int nearest = Math.Min(Ticks - Left, Left);
        float fade = Math.Min(nearest / (float)FadeTicks, 1.0f);
        _window.SetFade(fade * fade);
        if (_outlined != null && _window is TextWindow text)
            stage.ShowOutline(this, _outlined, text.Colour);
        if (Left > 0)
            return;
        _window.IsVisible = false;
        stage.Windows.Remove(_window);
    }
}
