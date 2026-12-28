using Arc.Api.Client.Particles;
using ConsolesForever.Client.Particles;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Stock;

internal sealed class WavesProvider : ParticleProvider
{
    private readonly ISpriteProvider _sprites;

    internal WavesProvider(ISpriteProvider sprites)
    {
        _sprites = sprites;
    }

    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params) => new WavesParticle(level, x, y, z, ya >= 0.0, _sprites);
}
