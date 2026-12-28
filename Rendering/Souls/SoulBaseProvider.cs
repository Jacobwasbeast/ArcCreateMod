using Arc.Api.Client.Particles;
using ConsolesForever.Client.Particles;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Souls;

internal sealed class SoulBaseProvider : ParticleProvider
{
    private readonly ISpriteProvider _sprites;

    internal SoulBaseProvider(ISpriteProvider sprites)
    {
        _sprites = sprites;
    }

    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params) => new SoulBaseParticle(level, x, y, z, _sprites);
}
