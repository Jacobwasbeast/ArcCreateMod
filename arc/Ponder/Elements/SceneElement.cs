using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Playback;

namespace ArcCreate.Ponder.Elements;

internal abstract class SceneElement
{
    private float _lastFade = 1.0f;

    internal bool IsVisible { get; set; } = true;
    internal float Fade { get; private set; } = 1.0f;
    internal Vector3d Drift { get; set; }

    internal virtual void Tick(SceneStage stage) => _lastFade = Fade;

    internal void SetFade(float fade) => Fade = fade;

    internal void JumpToFade(float fade)
    {
        Fade = fade;
        _lastFade = fade;
    }

    internal float GetFade(float partialTicks) => _lastFade + (Fade - _lastFade) * partialTicks;
}
