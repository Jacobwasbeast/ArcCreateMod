using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Contraptions.Movement;

internal sealed class StickyMovement : BlockMovement
{
    public override bool IsSticky(BlockState state, Direction side) => true;
}
