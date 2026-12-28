using ConsolesForever.Blocks;
using ConsolesForever.Client.Particles;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering;

internal sealed class FluidDropProvider : ParticleProvider
{
    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params)
    {
        return new FluidDropParticle(level, x, y, z, xa, ya, za, Block.StateById(@params[0]), @params[1]);
    }
}
