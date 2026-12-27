using System;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;

namespace ArcCreate.Ponder.Playback;

internal sealed class ParticleStep : TimedStep
{
    private readonly Vector3d _at;
    private readonly ParticleEmitter _emit;
    private readonly float _perTick;
    private readonly Random _random = new();

    internal ParticleStep(Vector3d at, ParticleEmitter emit, float perTick, int ticks) : base(ticks)
    {
        _at = at;
        _emit = emit;
        _perTick = perTick;
    }

    protected override void Advance(SceneStage stage)
    {
        int count = (int)_perTick;
        if (_random.NextSingle() < _perTick - count)
            count++;
        for (int i = 0; i < count; i++)
            _emit(stage.World.Particles, _at);
    }
}
