using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Bearings;

public abstract class BearingBlock : FacingKineticBlock
{
    protected BearingBlock() : base(Material.Wood)
    {
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool HasShaftTowards(BlockState state, Direction face) => face == FacingOf(state).GetOpposite();

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return player.MayBuild() && !player.IsSneaking() && player.GetMainHandItem().IsEmpty();
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!TestUse(level, pos, state, player))
            return false;
        if (!level.IsClientSide && level.GetBlockEntity(pos) is BearingBlockEntity bearing)
            bearing.Toggle();
        return true;
    }

    protected override void OnTurned(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is BearingBlockEntity bearing)
            bearing.Disassemble();
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is BearingBlockEntity bearing)
            bearing.Disassemble();
        base.OnRemove(level, pos, state);
    }
}
