using System;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Playback;

internal sealed class ShowSectionStep : TimedStep
{
    internal const float Drift = 0.5f;

    private readonly SectionElement _section;
    private readonly Func<SceneStage, SectionElement> _findTarget;
    private readonly Direction _from;

    internal ShowSectionStep(SectionElement section, int ticks, Direction from,
        Func<SceneStage, SectionElement> findTarget) : base(ticks)
    {
        _section = section;
        _from = from;
        _findTarget = findTarget;
    }

    protected override void Start(SceneStage stage)
    {
        stage.Sections.Add(_section);
        _section.IsVisible = true;
        _section.JumpToFade(0.0f);
        _section.Drift = _from == null ? Vector3d.Zero : Vector3d.StepOf(_from) * Drift;
    }

    protected override void Advance(SceneStage stage)
    {
        float left = Ticks == 0 ? 0.0f : (float)Left / Ticks;
        _section.SetFade(1.0f - left * left);
        if (Left > 0)
            return;
        if (Ticks == 0)
            _section.JumpToFade(1.0f);
        if (_findTarget == null)
            return;
        _section.MergeInto(_findTarget(stage));
        stage.Sections.Remove(_section);
    }
}
