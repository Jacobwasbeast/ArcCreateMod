using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Elevators;

public sealed class ElevatorPulleyBlock : HorizontalKineticBlock
{
    public ElevatorPulleyBlock() : base(Material.Metal)
    {
    }

    public override DirectionAxis GetRotationAxis(BlockState state) => FacingOf(state).GetClockWise().Axis;

    public override bool HasShaftTowards(BlockState state, Direction face) => face.Axis == GetRotationAxis(state);

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateElevators.PulleyType.Instantiate();

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        Direction shaft = FindShaft(level, pos, false);
        return DefaultBlockState.SetValue(FacingProperty,
            shaft?.GetClockWise() ?? placer.GetDirection().GetOpposite());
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
        if (!level.IsClientSide && level.GetBlockEntity(pos) is ElevatorPulleyBlockEntity pulley)
            pulley.StartOrStop();
        return true;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is ElevatorPulleyBlockEntity pulley)
            pulley.Disassemble();
        base.OnRemove(level, pos, state);
    }
}
