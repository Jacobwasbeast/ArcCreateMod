using Arc.Api.Client.Particles;
using ConsolesForever.Client.Particles;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering;

internal sealed class SteamJetProvider : ParticleProvider
{
    private readonly ISpriteProvider _sprites;

    internal SteamJetProvider(ISpriteProvider sprites)
    {
        _sprites = sprites;
    }

    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params)
    {
        return new SteamJetParticle(level, new Vec3(x, y, z), new Vec3(xa, ya, za), _sprites);
    }
}
