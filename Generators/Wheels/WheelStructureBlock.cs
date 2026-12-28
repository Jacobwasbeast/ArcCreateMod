using ArcCreate.Equipment.Goggles.Info;
using ArcCreate.Relays;
using ArcCreate.Shapes;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Generators.Wheels;

public sealed class WheelStructureBlock : Block, IWrenchTarget, IInfoProxy
{
    public WheelStructureBlock() : base(Material.Wood)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(DirectionalBlock.FacingProperty, Direction.UP));
    }

    internal BlockState GetState(Direction inwards)
    {
        return DefaultBlockState.SetValue(DirectionalBlock.FacingProperty, inwards);
    }

    internal static BlockPos? FindWheel(LevelSource level, BlockPos pos, BlockState state)
    {
        BlockPos edge = pos.Relative(state.GetValue(DirectionalBlock.FacingProperty));
        BlockState beside = level.GetBlockState(edge);
        if (beside.GetBlock() is not WheelStructureBlock)
            return IsHeldBy(beside, state) ? edge : null;
        BlockPos centre = edge.Relative(beside.GetValue(DirectionalBlock.FacingProperty));
        return IsHeldBy(level.GetBlockState(centre), beside) ? centre : null;
    }

    private static bool IsHeldBy(BlockState wheel, BlockState structure)
    {
        return wheel.GetBlock() is LargeWaterWheelBlock block &&
               block.GetRotationAxis(wheel) != structure.GetValue(DirectionalBlock.FacingProperty).Axis;
    }

    BlockPos IInfoProxy.FindInfoSource(LevelSource level, BlockPos pos, BlockState state)
    {
        return FindWheel(level, pos, state) ?? pos;
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player) => false;

    public BlockPos GetWrenched(Level level, BlockPos pos, BlockState state) => FindWheel(level, pos, state) ?? pos;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        return FindWheel(level, pos, state) is { } wheel && WheelWood.TryApply(level, wheel, player, hand);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && FindWheel(level, pos, state) is { } wheel)
            level.DestroyBlock(wheel, true);
        base.OnRemove(level, pos, state);
    }

    public override bool PlayerWillDestroy(Level level, BlockPos pos, BlockState state, Player player)
    {
        if (!level.IsClientSide && player.Abilities.Instabuild && FindWheel(level, pos, state) is { } wheel)
            level.DestroyBlock(wheel, false);
        return base.PlayerWillDestroy(level, pos, state, player);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide)
            return;
        if (FindWheel(level, pos, state) is { } wheel)
            CreateRotation.LargeWaterWheel.ScheduleCheck(level, wheel);
        else if (!level.IsBlockToBeTickedAt(pos, this))
            level.AddToTickNextTick(pos, this, 1);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (FindWheel(level, pos, state) == null)
            level.RemoveBlock(pos);
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Invisible;

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => FaceSupport.Find(state, direction);

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Block;

    public override Item GetResource(BlockState state, Random random, int lootBonus) => Items.Air;

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return new ItemInstance(CreateRotation.LargeWaterWheel);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return GetState(rotation.Rotate(state.GetValue(DirectionalBlock.FacingProperty)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return GetState(mirror.Apply(state.GetValue(DirectionalBlock.FacingProperty)));
    }

    public override BlockState GetBlockState(int data) => GetState(Direction.From3DDataValue(data));

    public override int ConvertBlockStateToLegacyData(BlockState state)
    {
        return state.GetValue(DirectionalBlock.FacingProperty).Data3D;
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { DirectionalBlock.FacingProperty }, 1);
    }
}
