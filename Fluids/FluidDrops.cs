using Arc.Api.Transfer;
using ArcCreate.Fluids.Liquids;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Fluids;

internal sealed class FluidDrops
{
    private readonly int[] _fluid;

    internal FluidDrops(FluidVariant fluid)
    {
        _fluid = new[]
        {
            Block.GetStateId(fluid.Fluid.DefaultBlockState),
            fluid.Fluid is StoredFluidBlock stored ? stored.GetTint(fluid) : StoredFluidBlock.Untinted
        };
    }

    internal int[] Arguments => _fluid;

    internal void Add(Level level, Vec3 at, float xa, float ya, float za)
    {
        level.AddParticle(CreateMod.FluidDrop, at.X, at.Y, at.Z, xa, ya, za, _fluid);
    }
}
