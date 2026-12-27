using System.Collections.Generic;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Decoration.Metalwork;

public sealed class GirderShaftBlock : KineticBlock
{
    private static readonly BoxSet s_shaftAlongX = new((4, 2, 0, 12, 14, 16), (0, 5, 5, 16, 11, 11));
    private static readonly BoxSet s_shaftAlongZ = new((0, 2, 4, 16, 14, 12), (5, 5, 0, 11, 11, 16));

    public GirderShaftBlock() : base(Material.Metal)
    {
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(GetState(StateDefinition.Any(), DirectionAxis.X, false, false));
    }

    private static EnumProperty<DirectionAxis> Axis { get; } = new("axis", typeof(DirectionAxis),
        new HashSet<DirectionAxis> { DirectionAxis.X, DirectionAxis.Z });

    internal static bool Reaches(BlockState state, DirectionAxis axis)
    {
        return axis != DirectionAxis.Y && axis != state.GetValue(Axis);
    }

    internal BlockState GetState(DirectionAxis axis, bool top, bool bottom)
    {
        return GetState(DefaultBlockState, axis, top, bottom);
    }

    public override DirectionAxis GetRotationAxis(BlockState state) => state.GetValue(Axis);

    public override bool HasShaftTowards(BlockState state, Direction face) => face.Axis == state.GetValue(Axis);

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.RelayType.Instantiate();

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool CanContainLiquid(BlockState state) => true;

    public override Item GetResource(BlockState state, Random random, int lootBonus)
    {
        return Item.ByBlock(CreateMetalwork.Girder);
    }

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return new ItemInstance(CreateMetalwork.Girder);
    }

    public override void SpawnResources(Level level, BlockPos pos, BlockState state, float chance, int lootBonus)
    {
        base.SpawnResources(level, pos, state, chance, lootBonus);
        if (!level.IsClientSide && level.Random.NextFloat() <= chance)
            PopResource(level, pos, new ItemInstance(CreateMod.Shaft));
    }

    public override bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        BlockState girder = CreateMetalwork.Girder.GetBeam(state.GetValue(Axis) == DirectionAxis.X
                ? DirectionAxis.Z
                : DirectionAxis.X)
            .SetValue(GirderBlock.Top, state.GetValue(GirderBlock.Top))
            .SetValue(GirderBlock.Bottom, state.GetValue(GirderBlock.Bottom));
        level.SetBlock(pos, girder, UpdateAll, false);
        if (!player.Abilities.Instabuild)
            player.Inventory.PlaceItemBackInInventory(level, new ItemInstance(CreateMod.Shaft));
        return true;
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        Direction side = AxisMath.Straight(fromPos.Subtract(pos));
        if (level.IsClientSide || side == null || side.Axis != DirectionAxis.Y)
            return;
        BlockState updated = state;
        if (GirderBlock.IsLoose(level, fromPos))
            updated = updated.SetValue(side == Direction.UP ? GirderBlock.Top : GirderBlock.Bottom, false);
        updated = GirderBlock.ConnectEnd(level, pos, updated, side);
        if (updated != state)
            level.SetBlock(pos, updated, UpdateAll, false);
    }

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => GetBoxes(state).Outline;

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        GetBoxes(state).AddCollisions(this, pos, entityBox, collidingBoxes);
    }

    public override void GetOutlineAABBs(BlockState state, Level level, BlockPos pos, List<AABB> boxes)
    {
        GetBoxes(state).AddOutlines(pos, boxes);
    }

    public override HitResult Clip(BlockState state, Level level, BlockPos pos, Vec3 from, Vec3 to)
    {
        return GetBoxes(state).Clip(this, pos, from, to);
    }

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction)
    {
        return direction.Axis == DirectionAxis.Y ? BlockFaceShape.CenterBig : BlockFaceShape.Undefined;
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Axis, rotation.Rotate(AxisMath.Positive(state.GetValue(Axis))).Axis);
    }

    public override BlockState GetBlockState(int data) => DefaultBlockState;

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        Property[] properties = { Axis, GirderBlock.Top, GirderBlock.Bottom };
        return new BlockStateDefinition(this, properties, (uint)properties.Length);
    }

    private static BlockState GetState(BlockState state, DirectionAxis axis, bool top, bool bottom)
    {
        return state.SetValue(Axis, axis).SetValue(GirderBlock.Top, top).SetValue(GirderBlock.Bottom, bottom);
    }

    private static BoxSet GetBoxes(BlockState state)
    {
        return state.GetValue(Axis) == DirectionAxis.X ? s_shaftAlongX : s_shaftAlongZ;
    }
}
