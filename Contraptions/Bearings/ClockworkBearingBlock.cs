using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Bearings;

public sealed class ClockworkBearingBlock : BearingBlock
{
    public override BlockEntity NewBlockEntity(Level level, int data)
    {
        return CreateContraptions.ClockworkBearingType.Instantiate();
    }
}
