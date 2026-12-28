using ArcCreate.Contraptions.Movement;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Generators;

public abstract class HandleBlock : FacingKineticBlock
{
    internal static BlockMovement Movement { get; } = new SupportedMovement(state => FacingOf(state).GetOpposite());

    protected HandleBlock(Material material) : base(material)
    {
    }

    public override bool HasShaftTowards(BlockState state, Direction face) => face == FacingOf(state).GetOpposite();

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        Direction shaft = placer.IsSneaking() ? null : FindShaft(level, pos);
        return DefaultBlockState.SetValue(Facing, shaft?.GetOpposite() ?? direction);
    }

    public override bool CanStand(Level level, BlockPos pos, BlockState state)
    {
        return Collision.Exists(level, pos.Relative(FacingOf(state).GetOpposite()));
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (!level.IsClientSide && fromPos == pos.Relative(FacingOf(state).GetOpposite()) &&
            !CanStand(level, pos, state))
            level.DestroyBlock(pos, true);
    }
}
