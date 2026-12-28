using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Movement;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Redstone.Contacts;

internal sealed class ContactMovement : BlockMovement
{
    public override BlockState Capture(Level level, BlockPos pos, BlockState state)
    {
        return ContactBlock.SetPowered(state, true);
    }

    public override BlockState Turn(BlockState state, StructureTransform transform)
    {
        return ContactBlock.SetPowered(base.Turn(state, transform), false);
    }
}
