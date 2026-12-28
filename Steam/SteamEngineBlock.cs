using System.Collections.Generic;
using ArcCreate.Fluids.Tanks;
using ArcCreate.Kinetics;
using ArcCreate.Relays;
using ArcCreate.Shapes;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Steam;

public sealed class SteamEngineBlock : BaseEntityBlock, IWrenchable, IBoilerPart
{
    internal const int ShaftDistance = 2;

    private static readonly BoxShape s_shape = new((1.0, 0.0, 1.0, 15.0, 3.0, 15.0), (3.0, 0.0, 3.0, 13.0, 15.0, 13.0),
        (1.0, 5.0, 4.0, 15.0, 13.0, 12.0));

    public SteamEngineBlock() : base(Material.Metal)
    {
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Face, GrindstoneBlock.Floor)
            .SetValue(Facing, Direction.North));
    }

    public bool IsEngine => true;

    private static AbstractProperty<AttachFace> Face => GrindstoneBlock.Face;

    private static DirectionProperty Facing => HorizontalDirectionalBlock.FacingProperty;

    internal static Direction GetUp(BlockState state)
    {
        AttachFace face = state.GetValue(Face);
        if (face == GrindstoneBlock.Wall)
            return state.GetValue(Facing);
        return face == GrindstoneBlock.Floor ? Direction.UP : Direction.Down;
    }

    internal static DirectionAxis GetNarrowAxis(BlockState state)
    {
        return state.GetValue(Face) == GrindstoneBlock.Wall ? DirectionAxis.Y : state.GetValue(Facing).Axis;
    }

    internal static Direction GetHorizontal(BlockState state) => state.GetValue(Facing);

    internal static BlockPos GetShaftPos(BlockState state, BlockPos pos) => pos.Relative(GetUp(state), ShaftDistance);

    internal static bool CanTurn(BlockState engine, BlockState shaft)
    {
        return shaft.GetBlock() is ShaftBlock { Cog: CogSize.None } or PoweredShaftBlock &&
               CanTurn(engine, ((KineticBlock)shaft.GetBlock()).GetRotationAxis(shaft));
    }

    internal static bool CanTurn(BlockState engine, DirectionAxis shaft) => shaft != GetUp(engine).Axis;

    public Direction GetTankSide(BlockState state) => GetUp(state).GetOpposite();

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateSteam.EngineType.Instantiate();

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => FaceSupport.Find(state, direction);

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return s_shape.GetOutline(GetUp(state), GetNarrowAxis(state));
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        s_shape.Collide(pos, entityBox, collidingBoxes, GetUp(state), GetNarrowAxis(state));
    }

    public override bool MayPlace(Level level, BlockPos pos, Direction direction)
    {
        if (!base.MayPlace(level, pos, direction))
            return false;
        foreach (Direction side in Direction.Values)
            if (IsTank(level, pos.Relative(side)))
                return true;
        return false;
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        if (IsTank(level, pos.Relative(direction.GetOpposite())))
            return Attach(direction, placer);
        foreach (Direction side in LookOrder.Find(placer))
            if (IsTank(level, pos.Relative(side)))
                return Attach(side.GetOpposite(), placer);
        return DefaultBlockState;
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        base.OnPlace(level, pos, state);
        if (level.IsClientSide)
            return;
        TankBlock.Find(level, pos.Relative(GetTankSide(state)))?.UpdateBoiler();
        BlockPos shaftPos = GetShaftPos(state, pos);
        BlockState shaft = level.GetBlockState(shaftPos);
        if (shaft.GetBlock() is ShaftBlock block && CanTurn(state, shaft))
            level.SetBlock(shaftPos, CreateSteam.PoweredShaft.GetState(block.GetRotationAxis(shaft)), UpdateAll,
                false);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        if (level.IsClientSide)
            return;
        TankBlock.Find(level, pos.Relative(GetTankSide(state)))?.UpdateBoiler();
        BlockPos shaftPos = GetShaftPos(state, pos);
        if (level.GetBlockEntity(shaftPos) is not PoweredShaftBlockEntity shaft)
            return;
        shaft.Release(pos);
        level.AddToTickNextTick(shaftPos, CreateSteam.PoweredShaft, 1);
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return IsShaft(player.GetMainHandItem()) && PlacementAid.IsFree(level, GetShaftPos(state, pos));
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!IsShaft(player.GetItemInHand(hand)))
            return false;
        DirectionAxis across = GetUp(state).Axis;
        Direction along = System.Array.Find(LookOrder.Find(player), candidate => candidate.Axis != across);
        return PlacementAid.Place(player, level, hand, GetShaftPos(state, pos),
            CreateSteam.PoweredShaft.GetState(along.Axis));
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        if (face.Axis != DirectionAxis.Y)
            return false;
        BlockState turned = state.SetValue(Facing, state.GetValue(Facing).GetClockWise());
        if (!IsTank(level, pos.Relative(GetTankSide(turned))))
            return false;
        level.SetBlock(pos, turned, UpdateAll, false);
        return true;
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Facing, rotation.Rotate(state.GetValue(Facing)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return Rotate(state, mirror.GetRotation(state.GetValue(Facing)));
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("waterlogged", "false");
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Face, Facing }, 2);
    }

    private BlockState Attach(Direction up, LivingEntity placer)
    {
        if (up.Axis != DirectionAxis.Y)
            return DefaultBlockState.SetValue(Face, GrindstoneBlock.Wall).SetValue(Facing, up);
        return DefaultBlockState
            .SetValue(Face, up == Direction.UP ? GrindstoneBlock.Floor : GrindstoneBlock.Ceiling)
            .SetValue(Facing, placer.GetDirection());
    }

    private static bool IsTank(Level level, BlockPos pos) => level.GetBlockState(pos).GetBlock() is TankBlock;

    private static bool IsShaft(ItemInstance held) => held.GetItem() == Item.ByBlock(CreateMod.Shaft);
}
