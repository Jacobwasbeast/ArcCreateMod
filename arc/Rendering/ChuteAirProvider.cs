using Arc.Api.Client.Particles;
using ConsolesForever.Client.Particles;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering;

internal sealed class ChuteAirProvider : ParticleProvider
{
    private const float DataScale = 1000.0f;

    private readonly ISpriteProvider _sprites;

    internal ChuteAirProvider(ISpriteProvider sprites)
    {
        _sprites = sprites;
    }

    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params)
    {
        return new ChuteAirParticle(level, new Vec3(x, y, z), new Vec3(xa, ya, za), @params[0] / DataScale,
            @params[1] / DataScale, _sprites);
    }
}
