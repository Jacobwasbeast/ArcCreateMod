using ConsolesForever.Blocks.States;

namespace ArcCreate.Contraptions.Movement;

internal class BrittleMovement : BlockMovement
{
    public sealed override bool IsBrittle(BlockState state) => true;
}
