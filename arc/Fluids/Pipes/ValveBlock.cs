using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Fluids.Pipes;

public sealed class ValveBlock : SidewaysKineticBlock, IPipeBlock
{
    private const double Near = 2.0 / 16.0;
    private const double Far = 14.0 / 16.0;

    private static readonly AABB[] s_shapes =
    {
        AABB.NewPermanent(0.0, Near, Near, 1.0, Far, Far),
        AABB.NewPermanent(Near, 0.0, Near, Far, 1.0, Far),
        AABB.NewPermanent(Near, Near, 0.0, Far, Far, 1.0)
    };

    public ValveBlock() : base(Material.Metal)
    {
        StoresAllStates = true;
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.UP).SetValue(AlongFirst, false)
            .SetValue(Enabled, false));
    }

    internal static BooleanProperty Enabled { get; } = new("enabled");

    public bool IsOpenAt(BlockState state, Direction side) => side.Axis == GetCrossAxis(state);

    public bool LetsThrough(BlockState state) => state.GetValue(Enabled);

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.ValveType.Instantiate();

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return s_shapes[(int)GetCrossAxis(state).Id];
    }

    protected override bool PrefersCross(Level level, BlockPos pos, Direction side)
    {
        return PipeSearch.CanConnect(level, pos.Relative(side), side);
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

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("waterlogged", "false");
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Facing, AlongFirst, Enabled }, 3);
    }
}
