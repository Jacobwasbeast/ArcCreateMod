using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Bearings;

public sealed class WindmillBearingBlock : BearingBlock
{
    public override BlockEntity NewBlockEntity(Level level, int data)
    {
        return CreateContraptions.WindmillBearingType.Instantiate();
    }
}
