using Arc.Api.Client.Particles;
using ConsolesForever.Client.Particles;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Souls;

internal sealed class SoulProvider : ParticleProvider
{
    private readonly ISpriteProvider _sprites;

    internal SoulProvider(ISpriteProvider sprites)
    {
        _sprites = sprites;
    }

    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params) => new SoulParticle(level, x, y, z, _sprites);
}
