using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Playback;

internal sealed class ShowModelStep : TimedStep
{
    private readonly ModelElement _model;

    internal ShowModelStep(ModelElement model, int ticks) : base(ticks)
    {
        _model = model;
    }

    protected override void Start(SceneStage stage)
    {
        stage.Models.Add(_model);
        _model.IsVisible = true;
        _model.JumpToFade(0.0f);
        _model.Drift = Vector3d.StepOf(Direction.Down) * ShowSectionStep.Drift;
    }

    protected override void Advance(SceneStage stage)
    {
        float left = Ticks == 0 ? 0.0f : (float)Left / Ticks;
        _model.SetFade(1.0f - left * left);
    }
}
