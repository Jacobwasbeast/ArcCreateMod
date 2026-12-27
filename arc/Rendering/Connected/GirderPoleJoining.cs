using ArcCreate.Decoration.Metalwork;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Connected;

internal sealed class GirderPoleJoining : SheetJoining
{
    internal GirderPoleJoining() : base(new JoinedSheet(TileLayout.Vertical, "girder_pole_side"), null)
    {
    }

    internal override bool Covers(JoinedSheet sheet, BlockState state, Direction face)
    {
        return GirderBlock.IsPole(state) && base.Covers(sheet, state, face);
    }

    protected override bool Matches(BlockState state, BlockState other, Direction face)
    {
        return other.GetBlock() == state.GetBlock() && GirderBlock.IsPole(other);
    }
}
