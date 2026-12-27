using Arc.Api.Client.Models;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Connected;

internal sealed class PaneJoining : SheetJoining
{
    internal PaneJoining(params JoinedSheet[] looks) : base(looks)
    {
    }

    protected override bool IsCovered(BlockModelContext context, BlockPos beside, Direction face) => false;

    protected override bool FlipsAcross(BlockState state, Direction face)
    {
        return face.AxisDirection == AxisDirection.Negative;
    }
}
