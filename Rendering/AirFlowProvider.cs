using Arc.Api.Client.Particles;
using ArcCreate.Fans;
using ConsolesForever.Client.Particles;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering;

internal sealed class AirFlowProvider : ParticleProvider
{
    private readonly ISpriteProvider _sprites;

    internal AirFlowProvider(ISpriteProvider sprites)
    {
        _sprites = sprites;
    }

    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params)
    {
        return level.GetBlockEntity(new BlockPos(@params[0], @params[1], @params[2])) is FanBlockEntity fan
            ? new AirFlowParticle(level, fan, x, y, z, _sprites)
            : null;
    }
}
