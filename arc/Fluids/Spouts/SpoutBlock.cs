using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Fluids.Spouts;

public sealed class SpoutBlock : FluidMachineBlock
{
    private const double Near = 1.0 / 16.0;
    private const double Far = 15.0 / 16.0;

    public SpoutBlock() : base(AABB.NewPermanent(Near, 0.0, Near, Far, 1.0, Far))
    {
    }

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.SpoutType.Instantiate();
}
