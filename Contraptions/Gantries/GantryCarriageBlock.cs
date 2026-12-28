using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Gantries;

public sealed class GantryCarriageBlock : SidewaysKineticBlock
{
    public GantryCarriageBlock() : base(Material.Stone)
    {
        StoresAllStates = true;
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.North).SetValue(AlongFirst, false));
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override BlockEntity NewBlockEntity(Level level, int data)
    {
        return CreateContraptions.GantryCarriageType.Instantiate();
    }

    public override bool CanStand(Level level, BlockPos pos, BlockState state)
    {
        Direction facing = FacingOf(state);
        BlockState shaft = level.GetBlockState(pos.Relative(facing.GetOpposite()));
        return GantryShaftBlock.IsShaft(shaft) && FacingOf(shaft).Axis != facing.Axis;
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return Align(level, pos, Place(direction, false));
    }

    private BlockState Align(Level level, BlockPos pos, BlockState state)
    {
        BlockState shaft = level.GetBlockState(pos.Relative(FacingOf(state).GetOpposite()));
        return !CanStand(level, pos, state) || GetCrossAxis(state) == FacingOf(shaft).Axis
            ? state
            : state.SetValue(AlongFirst, !state.GetValue(AlongFirst));
    }

    protected override BlockState FindTurned(Level level, BlockPos pos, BlockState state, Direction face)
    {
        return Align(level, pos, base.FindTurned(level, pos, state, face));
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        base.OnPlace(level, pos, state);
        (level.GetBlockEntity(pos) as GantryCarriageBlockEntity)?.StartIfReady();
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        if (level.IsClientSide || level.GetBlockEntity(pos) is not GantryCarriageBlockEntity carriage)
            return;
        BlockState aligned = Align(level, pos, state);
        if (!CanStand(level, pos, state))
            level.DestroyBlock(pos, true);
        else if (aligned != state)
            carriage.Reorient(aligned);
        else
            carriage.StartIfReady();
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return player.MayBuild() && !player.IsSneaking() && player.GetMainHandItem().IsEmpty();
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!TestUse(level, pos, state, player))
            return false;
        if (!level.IsClientSide)
            (level.GetBlockEntity(pos) as GantryCarriageBlockEntity)?.StartIfReady();
        return true;
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Facing, AlongFirst }, 2);
    }
}
