using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Fluids.Pipes;

public sealed class PumpBlock : FacingKineticBlock, IPipeBlock
{
    private const double Near = 2.0 / 16.0;
    private const double Far = 14.0 / 16.0;

    private static readonly AABB[] s_shapes =
    {
        AABB.NewPermanent(0.0, Near, Near, 1.0, Far, Far),
        AABB.NewPermanent(Near, 0.0, Near, Far, 1.0, Far),
        AABB.NewPermanent(Near, Near, 0.0, Far, Far, 1.0)
    };

    public PumpBlock() : base(Material.Metal)
    {
    }

    public override CogSize Cog => CogSize.Small;

    public bool IsOpenAt(BlockState state, Direction side) => side.Axis == GetRotationAxis(state);

    public bool LetsThrough(BlockState state) => true;

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool HasShaftTowards(BlockState state, Direction face) => false;

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.PumpType.Instantiate();

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return s_shapes[(int)GetRotationAxis(state).Id];
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        Direction look = Direction.FromVec3(placer.GetViewVector(1.0f));
        if (placer.IsSneaking())
            return DefaultBlockState.SetValue(Facing, look);
        Direction target = look.GetOpposite();
        Direction beside = null;
        foreach (Direction side in Direction.Values)
        {
            if (side == look || !PipeSearch.CanConnect(level, pos.Relative(side), side))
                continue;
            if (side == target)
                return DefaultBlockState.SetValue(Facing, target);
            beside = side;
        }

        return DefaultBlockState.SetValue(Facing, beside ?? target);
    }

    public override BlockState GetTurned(BlockState state, DirectionAxis around)
    {
        return state.SetValue(Facing, FacingOf(state).GetOpposite());
    }

    protected override void OnTurned(Level level, BlockPos pos, BlockState state)
    {
        PipePropagator.Schedule(level, pos, this);
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        base.OnPlace(level, pos, state);
        PipePropagator.Schedule(level, pos, this);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        PipePropagator.OnNeighborChanged(level, pos, state, fromPos);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        PipePropagator.Rebuild(level, pos, state);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide)
            PipePropagator.Rebuild(level, pos, state);
        base.OnRemove(level, pos, state);
    }
}
