using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Playback;

internal sealed class HideElementStep : TimedStep
{
    private readonly SceneElement _element;
    private readonly Direction _towards;

    internal HideElementStep(SceneElement element, int ticks, Direction towards) : base(ticks)
    {
        _element = element;
        _towards = towards;
    }

    protected override void Start(SceneStage stage)
    {
        _element.IsVisible = true;
        _element.JumpToFade(1.0f);
        _element.Drift = _towards == null ? Vector3d.Zero : Vector3d.StepOf(_towards) * ShowSectionStep.Drift;
    }

    protected override void Advance(SceneStage stage)
    {
        float gone = Ticks == 0 ? 1.0f : 1.0f - (float)Left / Ticks;
        _element.SetFade(1.0f - gone * gone);
        if (Left > 0)
            return;
        _element.IsVisible = false;
        _element.JumpToFade(0.0f);
        if (_element is SectionElement section)
            stage.Sections.Remove(section);
        else if (_element is ModelElement model)
            stage.Models.Remove(model);
    }
}
