using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Generators.Wheels;

public sealed class WaterWheelBlock : FacingKineticBlock
{
    public WaterWheelBlock() : base(Material.Wood)
    {
    }

    internal override (float From, float To) SpinRing => (1.0f, 1.125f);

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool HasShaftTowards(BlockState state, Direction face) => face.Axis == GetRotationAxis(state);

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.WaterWheelType.Instantiate();

    public override bool CanStand(Level level, BlockPos pos, BlockState state)
    {
        DirectionAxis axis = GetRotationAxis(state);
        foreach (Direction side in Direction.Values)
        {
            BlockState beside = level.GetBlockState(pos.Relative(side));
            if (beside.GetBlock() == this && (GetRotationAxis(beside) != axis || side.Axis != axis))
                return false;
        }

        return true;
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        return WheelWood.TryApply(level, pos, player, hand);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is WaterWheelBlockEntity wheel)
            wheel.MarkFlowChanged();
    }
}
