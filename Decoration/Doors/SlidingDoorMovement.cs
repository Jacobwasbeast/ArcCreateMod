using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Movement;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration.Doors;

internal sealed class SlidingDoorMovement : DoorMovement
{
    public override bool IsNotSupportive(BlockState state, Direction side) => false;

    public override BlockState Capture(Level level, BlockPos pos, BlockState state)
    {
        return state.SetValue(SlidingDoorBlock.Shown, false);
    }

    public override BlockState Turn(BlockState state, StructureTransform transform)
    {
        BlockState turned = base.Turn(state, transform);
        return turned.SetValue(SlidingDoorBlock.Shown, !turned.GetValue(DoorBlock.Open))
            .SetValue(DoorBlock.Powered, false);
    }
}
