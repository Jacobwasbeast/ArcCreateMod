using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Logistics.Chutes;

public sealed class SmartChuteBlock : BaseChuteBlock
{
    public SmartChuteBlock()
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Powered, true));
    }

    private static BooleanProperty Powered { get; } = new("powered");

    internal static bool IsPowered(BlockState state) => state.GetValue(Powered);

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateLogistics.SmartChuteType.Instantiate();

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => BlockFaceShape.Solid;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(Powered, level.HasNeighborSignal(pos));
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        base.OnPlace(level, pos, state);
        ChuteLinks.Refresh(level, pos.Below());
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        if (!level.IsClientSide)
            level.AddToTickNextTick(pos, this, 1);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        bool isPowered = level.HasNeighborSignal(pos);
        if (IsPowered(state) != isPowered)
            level.SetBlock(pos, state.SetValue(Powered, isPowered), UpdateClients, false);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        (level.GetBlockEntity(pos) as SmartChuteBlockEntity)?.Filter.Drop(level, pos);
        base.OnRemove(level, pos, state);
        ChuteLinks.RefreshAround(level, pos, Direction.Down);
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Powered }, 1);
    }
}
