using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Movement;
using ConsolesForever.Blocks.States;

namespace ArcCreate.Fluids.Pipes;

internal sealed class SixWayMovement : BlockMovement
{
    public override BlockState Turn(BlockState state, StructureTransform transform)
    {
        return ((SixWayPipeBlock)state.GetBlock()).Move(state, transform.Turn);
    }
}
