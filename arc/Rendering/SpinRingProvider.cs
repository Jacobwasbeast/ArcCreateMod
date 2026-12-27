using System;
using Arc.Api.Client.Particles;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Kinetics;
using ConsolesForever.Client.Particles;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering;

internal sealed class SpinRingProvider : ParticleProvider
{
    private const int Dots = 20;
    private const int Life = 20;
    private const float RadiusScale = 1000.0f;

    private readonly ISpriteProvider _sprites;

    internal SpinRingProvider(ISpriteProvider sprites)
    {
        _sprites = sprites;
    }

    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params)
    {
        return new SpinRingParticle(level, new Vector3d(x, y, z), DirectionAxis.Values[@params[4]], @params[0],
            @params[1], @params[2] / RadiusScale, @params[3] / RadiusScale, Life, _sprites);
    }

    internal static void Show(Level level, BlockPos pos, KineticBlock block, DirectionAxis axis, float speed,
        int colour)
    {
        (float from, float to) = block.SpinRing;
        int[] shape =
        {
            colour, SpeedLevel.Of(speed).ParticleSpeed * Math.Sign(speed), (int)(from * RadiusScale),
            (int)(to * RadiusScale), (int)axis.Id
        };
        for (int i = 0; i < Dots; i++)
            level.AddParticle(CreateMod.SpinRing, pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, 0.0, 0.0, 0.0, shape);
    }
}
