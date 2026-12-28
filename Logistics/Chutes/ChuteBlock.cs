using System.Collections.Generic;
using ArcCreate.Decoration.Metalwork;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Logistics.Chutes;

public sealed class ChuteBlock : BaseChuteBlock
{
    private const float CasingVolume = 0.5f;
    private const float CasingPitch = 1.05f;
    private const float SoundRange = 16.0f;

    internal static DirectionProperty Facing { get; } = new("facing", new HashSet<Direction>
    {
        Direction.Down, Direction.North, Direction.South, Direction.West, Direction.East
    });

    internal static EnumProperty<ChuteShape> Shape { get; } = new("shape", typeof(ChuteShape),
        new HashSet<ChuteShape>
        {
            ChuteShape.Normal, ChuteShape.Window, ChuteShape.Intersection, ChuteShape.Encased
        });

    public ChuteBlock()
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.Down)
            .SetValue(Shape, ChuteShape.Normal));
    }

    internal static ChuteShape ShapeOf(BlockState state) => state.GetValue(Shape);

    internal override Direction FacingOf(BlockState state) => state.GetValue(Facing);

    internal override bool IsOpen(BlockState state)
    {
        return FacingOf(state) == Direction.Down || ShapeOf(state) == ChuteShape.Intersection;
    }

    internal override bool HasWindow(BlockState state) => ShapeOf(state) == ChuteShape.Window;

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.ChuteType.Instantiate();

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return ChuteShapes.GetOutline(FacingOf(state), ShapeOf(state));
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        foreach (AABB box in ChuteShapes.GetBoxes(FacingOf(state), ShapeOf(state)))
            AddCollisionAABB(pos, entityBox, collidingBoxes, box);
    }

    public override bool MayPlace(Level level, BlockPos pos)
    {
        Direction above = FindFacing(level.GetBlockState(pos.Above()));
        return (above == null || above == Direction.Down) && base.MayPlace(level, pos);
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return direction.Axis == DirectionAxis.Y || placer.IsSneaking()
            ? DefaultBlockState
            : ChuteLinks.Connect(level, pos, DefaultBlockState.SetValue(Facing, direction));
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        base.OnPlace(level, pos, state);
        ChuteLinks.Refresh(level, ChuteLinks.GetTargetPos(pos, FacingOf(state)));
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        if (fromPos.Equals(pos.Above()))
            ChuteLinks.Refresh(level, pos);
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return CanEncase(state, player.GetMainHandItem()) || base.TestUse(level, pos, state, player);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!player.Abilities.MayBuild || !CanEncase(state, player.GetItemInHand(hand)))
            return base.Use(level, pos, state, player, hand, direction, hitX, hitY, hitZ, clientSide);
        if (level.IsClientSide)
            return true;
        level.SetBlock(pos, state.SetValue(Shape, ChuteShape.Encased), UpdateAll, false);
        level.PlaySound(null, pos, SoundType.NetheriteBlock.HitSound, SoundSource.Blocks, CasingVolume, CasingPitch,
            SoundRange);
        return true;
    }

    public override bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        if (ShapeOf(state) == ChuteShape.Encased)
        {
            level.LevelEvent(LevelEvent.ParticlesDestroyBlock, pos,
                GetStateId(CreateMetalwork.IndustrialIron.DefaultBlockState));
            return level.SetBlock(pos, state.SetValue(Shape, ChuteShape.Normal), UpdateAll, false);
        }

        if (FacingOf(state) != Direction.Down || ShapeOf(state) == ChuteShape.Intersection)
            return false;
        return level.SetBlock(pos, state.SetValue(Shape, HasWindow(state) ? ChuteShape.Normal : ChuteShape.Window),
            UpdateAll, false);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        ChuteLinks.RefreshAround(level, pos, FacingOf(state));
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Facing, rotation.Rotate(FacingOf(state)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return state.SetValue(Facing, mirror.Apply(FacingOf(state)));
    }

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("waterlogged", "false");
    }

    private static bool CanEncase(BlockState state, ItemInstance held)
    {
        return !ShapeOf(state).IsFull && held.GetItem() == Item.ByBlock(CreateMetalwork.IndustrialIron);
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Facing, Shape }, 2);
    }
}
