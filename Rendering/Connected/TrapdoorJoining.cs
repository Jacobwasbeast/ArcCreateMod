using Arc.Api.Client.Models;
using ArcCreate.Decoration.Doors;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Connected;

internal sealed class TrapdoorJoining : SheetJoining
{
    internal TrapdoorJoining(JoinedSheet sheet) : base(sheet)
    {
    }

    protected override bool Joins(BlockModelContext context, BlockState other, BlockPos beside, Direction face,
        Direction across, Direction along)
    {
        return other.GetBlock() == context.State.GetBlock() &&
               TrainTrapdoorBlock.IsJoined(context.State, other, across ?? along);
    }
}
