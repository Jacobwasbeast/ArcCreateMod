using ArcCreate.Decoration;
using ArcCreate.Materials;
using ArcCreate.Shapes;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Portals;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Trains.Bogeys;

public sealed class BogeyBlock : PropertyBlock, IWrenchable, IEntityBlock
{
    private const double SmallRadius = 6.5 / 16.0;
    private const double LargeRadius = 12.5 / 16.0;

    public BogeyBlock(bool isLarge) : base(Material.Metal, PortalBlock.Axis)
    {
        IsLarge = isLarge;
        BlockEntity = true;
        RegisterDefaultState(StateDefinition.Any().SetValue(PortalBlock.Axis, DirectionAxis.X));
    }

    internal bool IsLarge { get; }

    internal static double GetWheelRadius(bool isLarge) => isLarge ? LargeRadius : SmallRadius;

    internal static DirectionAxis AxisOf(BlockState state) => state.GetValue(PortalBlock.Axis);

    internal BlockState Along(DirectionAxis axis) => DefaultBlockState.SetValue(PortalBlock.Axis, axis);

    internal static BlockState Resize(BlockState state)
    {
        BogeyBlock other = state.GetBlock() is BogeyBlock { IsLarge: true } ? CreateBogeys.Small : CreateBogeys.Large;
        return other.Along(AxisOf(state));
    }

    public BlockEntity NewBlockEntity(Level level, int data) => CreateBogeys.BogeyType.Instantiate();

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool IsCubeShaped(BlockState state) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => FaceSupport.Find(state, direction);

    public override bool IsSolidRender(BlockState state) => false;

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("waterlogged", "false");
    }

    public override bool CanContainLiquid(BlockState state) => true;

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return rotation == Rotation.None || rotation == Rotation.Clockwise180
            ? state
            : Along(AxisOf(state) == DirectionAxis.X ? DirectionAxis.Z : DirectionAxis.X);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override Item GetResource(BlockState state, Random random, int lootBonus)
    {
        return new ItemInstance(CreateMaterials.RailwayCasing).GetItem();
    }

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return new ItemInstance(CreateMaterials.RailwayCasing);
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        return level.IsClientSide || level.SetBlock(pos, Resize(state), UpdateAll, false);
    }
}
