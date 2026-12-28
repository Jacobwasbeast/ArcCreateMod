using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Bearings;

public sealed class MechanicalBearingBlock : BearingBlock
{
    public override BlockEntity NewBlockEntity(Level level, int data)
    {
        return CreateContraptions.MechanicalBearingType.Instantiate();
    }
}
