using ArcCreate.Trains.Curves;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Trains.Tracks;

public sealed class JointTrackBlock : TrackBlock, IEntityBlock, IWrenchRemoved
{
    public JointTrackBlock()
    {
        BlockEntity = true;
    }

    protected override bool IsJoint => true;

    public BlockEntity NewBlockEntity(Level level, int data) => new JointTrackBlockEntity();

    public override bool PlayerWillDestroy(Level level, BlockPos pos, BlockState state, Player player)
    {
        if (!level.IsClientSide && player.Abilities.Instabuild &&
            level.GetBlockEntity(pos) is JointTrackBlockEntity joint)
            joint.DropsCurves = false;
        return base.PlayerWillDestroy(level, pos, state, player);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is JointTrackBlockEntity joint)
        {
            joint.DropsCurves &= !Is(level.GetBlockState(pos));
            joint.Discard();
        }

        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public void OnWrenchRemoval(Level level, BlockPos pos, Player player)
    {
        if (level.GetBlockEntity(pos) is not JointTrackBlockEntity joint)
            return;
        joint.DropsCurves = false;
        if (player.Abilities.Instabuild)
            return;
        foreach (Curve curve in joint.Curves)
            CurveItems.Give(curve, player);
    }
}
