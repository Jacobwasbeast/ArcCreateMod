using ArcCreate.Contraptions.Actors;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration.Seats;

internal sealed class SeatActor : ActorBehaviour
{
    private const double SlabTop = 1.0;
    private const double BlockTop = 1.5;

    public override void Visit(ActorContext context, BlockPos pos)
    {
        Level level = context.Level;
        if (level.IsClientSide || context.Contraption.Seats.FindRider(context.Block.Pos) is not { } rider)
            return;
        bool isSlab = IsLowerSlab(level.GetBlockState(pos));
        if (!isSlab && !level.IsSolidRender(pos))
            return;
        rider.StopRiding();
        rider.TeleportTo(pos.X + 0.5, pos.Y + (isSlab ? SlabTop : BlockTop), pos.Z + 0.5);
    }

    private static bool IsLowerSlab(BlockState state)
    {
        return state.GetBlock() is HalfSlabBlock slab && !slab.IsFullSize() &&
               state.GetValue(HalfSlabBlock.Type) == HalfSlabBlock.Bottom;
    }
}
