using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Movement;
using ConsolesForever.Blocks.States;

namespace ArcCreate.Redstone.Detectors;

internal sealed class DetectorMovement : BlockMovement
{
    public override BlockState Turn(BlockState state, StructureTransform transform)
    {
        return transform.IsTilted
            ? DetectorBlock.Aim(state, transform.Turn(DetectorBlock.TargetOf(state)))
            : base.Turn(state, transform);
    }
}
