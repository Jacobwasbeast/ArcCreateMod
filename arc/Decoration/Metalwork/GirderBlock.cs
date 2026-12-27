using System.Collections.Generic;
using ArcCreate.Kinetics;
using ArcCreate.Logistics.Chutes;
using ArcCreate.Settings.Server;
using ArcCreate.Trains.Tracks;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Decoration.Metalwork;

public sealed class GirderBlock : BoxedBlock, IWrenchable
{
    private const float ShaftVolume = 0.5f;
    private const float ShaftPitch = 1.25f;
    private const float SoundRange = 16.0f;

    private static readonly BoxSet s_pole = new((4, 0, 4, 12, 16, 12));
    private static readonly BoxSet s_alongX = new((0, 2, 4, 16, 14, 12));
    private static readonly BoxSet s_alongZ = new((4, 2, 0, 12, 14, 16));
    private static readonly BoxSet s_cross = new((3, 0, 3, 13, 16, 13), (0, 2, 4, 16, 14, 12), (4, 2, 0, 12, 14, 16));

    public GirderBlock() : base(Material.Metal, AlongX, AlongZ, Top, Bottom, Axis)
    {
        RegisterDefaultState(StateDefinition.Any().SetValue(Axis, DirectionAxis.Y).SetValue(Top, false)
            .SetValue(Bottom, false).SetValue(AlongX, false).SetValue(AlongZ, false));
    }

    internal static AbstractProperty<bool> Top { get; } = (AbstractProperty<bool>)BooleanProperty.Create("top");

    internal static AbstractProperty<bool> Bottom { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("bottom");

    private static AbstractProperty<bool> AlongX { get; } = (AbstractProperty<bool>)BooleanProperty.Create("x");
    private static AbstractProperty<bool> AlongZ { get; } = (AbstractProperty<bool>)BooleanProperty.Create("z");

    private static EnumProperty<DirectionAxis> Axis { get; } = new("axis", typeof(DirectionAxis),
        new HashSet<DirectionAxis> { DirectionAxis.X, DirectionAxis.Y, DirectionAxis.Z });

    internal static bool IsPole(BlockState state) => !state.GetValue(AlongX) && !state.GetValue(AlongZ);

    internal static bool Reaches(BlockState state, DirectionAxis axis)
    {
        return axis != DirectionAxis.Y && state.GetValue(axis == DirectionAxis.X ? AlongX : AlongZ);
    }

    internal BlockState GetBeam(DirectionAxis axis)
    {
        return DefaultBlockState.SetValue(AlongX, axis == DirectionAxis.X).SetValue(AlongZ, axis == DirectionAxis.Z)
            .SetValue(Axis, axis);
    }

    public override bool CanContainLiquid(BlockState state) => true;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction)
    {
        return direction.Axis == DirectionAxis.Y ? BlockFaceShape.CenterBig : BlockFaceShape.Undefined;
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        BlockState state = GetBeam(direction.Axis);
        foreach (Direction side in Direction.Values)
            state = Connect(level, pos, state, side);
        return state;
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        Direction side = AxisMath.Straight(fromPos.Subtract(pos));
        if (level.IsClientSide || side == null)
            return;
        BlockState updated = Refresh(level, pos, state, side);
        if (updated != state)
            level.SetBlock(pos, updated, UpdateAll, false);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (held.IsEmpty() || !player.Abilities.MayBuild)
            return false;
        if (held.GetItem() == Item.ByBlock(CreateMod.Shaft))
        {
            if (!level.IsClientSide)
                AddShaft(level, pos, state, player, held, direction);
            return true;
        }

        if (player.IsSneaking())
            return false;
        if (held.GetItem() is WrenchItem)
            return GirderWrench.Toggle(level, pos, state, hitX, hitY, hitZ);
        return held.GetItem() == Item.ByBlock(this) && Extend(level, pos, state, player, hand, hitX, hitY, hitZ);
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player) => false;

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        Direction turned = rotation.Rotate(AxisMath.Positive(state.GetValue(Axis)));
        state = state.SetValue(Axis, turned.Axis);
        return rotation.Rotate(Direction.East).Axis == DirectionAxis.X
            ? state
            : state.SetValue(AlongX, state.GetValue(AlongZ)).SetValue(AlongZ, state.GetValue(AlongX));
    }

    internal static BlockState Toggle(BlockState state, AbstractProperty<bool> end)
    {
        BlockState toggled = state.SetValue(end, !state.GetValue(end));
        if (toggled.GetValue(Top) && toggled.GetValue(Bottom) || toggled.GetValue(Axis) != DirectionAxis.Y)
            return toggled;
        return toggled.SetValue(Axis, toggled.GetValue(AlongX) ? DirectionAxis.X : DirectionAxis.Z);
    }

    internal static bool IsConnected(LevelSource level, BlockPos pos, BlockState state, Direction side)
    {
        if (state.GetBlock() is GirderBlock ? !Reaches(state, side.Axis) : !GirderShaftBlock.Reaches(state, side.Axis))
            return false;
        BlockPos besidePos = pos.Relative(side);
        BlockState beside = level.GetBlockState(besidePos);
        return IsFixture(beside, side) ||
               beside.GetBlockFaceShape(level, besidePos, side.GetOpposite()) == BlockFaceShape.Solid ||
               BaseChuteBlock.FindFacing(beside) == Direction.Down;
    }

    internal static BlockState ConnectEnd(LevelSource level, BlockPos pos, BlockState state, Direction side)
    {
        BlockState beside = level.GetBlockState(pos.Relative(side));
        bool isAttached = state.GetBlock() is GirderBlock && state.GetValue(Axis) == DirectionAxis.Y ||
                          beside.GetBlock() is GirderBlock or GirderShaftBlock || IsFixture(beside, side) ||
                          HangsFrom(level, pos.Relative(side), beside, side);
        return isAttached ? state.SetValue(side == Direction.UP ? Top : Bottom, true) : state;
    }

    internal static void FollowTrack(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() is not GirderBlock)
            return;
        BlockState updated = Refresh(level, pos, Refresh(level, pos, state, Direction.East), Direction.South);
        if (updated != state)
            level.SetBlock(pos, updated, UpdateAll, false);
    }

    internal static bool IsLoose(Level level, BlockPos pos)
    {
        return level.GetBlockState(pos).GetClipAABB(level, pos) == null;
    }

    protected override BoxSet GetBoxes(BlockState state)
    {
        if (state.GetValue(AlongX))
            return state.GetValue(AlongZ) ? s_cross : s_alongX;
        return state.GetValue(AlongZ) ? s_alongZ : s_pole;
    }

    private static bool IsFixture(BlockState state, Direction side)
    {
        return state.GetBlock() is IGirderFixture fixture && fixture.GetGirderSide(state) == side;
    }

    private static bool HangsFrom(LevelSource level, BlockPos pos, BlockState state, Direction side)
    {
        Block block = state.GetBlock();
        if (block is WallBlock)
            return HasPost(level, pos, state);
        if (block is LanternBlock)
            return state.GetValue(LanternBlock.Hanging) == (side == Direction.Down);
        if (block is ChainBlock)
            return state.GetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty) == DirectionAxis.Y;
        if (block is ButtonBlock)
            return state.GetValue(ButtonBlock.Facing) == side;
        if (block is LeverBlock)
            return state.GetValue(LeverBlock.Facing).Direction == side;
        return block is GrindstoneBlock && state.GetValue(GrindstoneBlock.Face) ==
            (side == Direction.UP ? GrindstoneBlock.Floor : GrindstoneBlock.Ceiling);
    }

    private static bool HasPost(LevelSource level, BlockPos pos, BlockState state)
    {
        Block wall = state.GetBlock();
        var identity = new BlockIdentity();
        wall.GetIdentity(wall.FillVirtualBlockStateProperties(state, level, pos), identity);
        return identity.Get("up") == "true";
    }

    private static BlockState Refresh(Level level, BlockPos pos, BlockState state, Direction side)
    {
        DirectionAxis axis = side.Axis;
        if (axis != DirectionAxis.Y)
        {
            if (state.GetValue(Axis) != axis && !IsConnected(level, pos, state, side) &&
                !IsConnected(level, pos, state, side.GetOpposite()))
                state = state.SetValue(axis == DirectionAxis.X ? AlongX : AlongZ, false);
        }
        else if (state.GetValue(Axis) != DirectionAxis.Y)
        {
            if (IsLoose(level, pos.Above()))
                state = state.SetValue(Top, false);
            if (IsLoose(level, pos.Below()))
                state = state.SetValue(Bottom, false);
        }

        return Connect(level, pos, Connect(level, pos, state, side), side.GetOpposite());
    }

    private static BlockState Connect(Level level, BlockPos pos, BlockState state, Direction side)
    {
        DirectionAxis axis = side.Axis;
        if (axis == DirectionAxis.Y)
            return ConnectEnd(level, pos, state, side);
        BlockState beside = level.GetBlockState(pos.Relative(side));
        bool isJoined = state.GetValue(Axis) == axis ||
                        beside.GetBlock() is GirderShaftBlock && GirderShaftBlock.Reaches(beside, axis) ||
                        beside.GetBlock() is GirderBlock && Reaches(beside, axis) || IsFixture(beside, side) ||
                        CarriesTrack(level, pos, axis);
        return isJoined ? state.SetValue(axis == DirectionAxis.X ? AlongX : AlongZ, true) : state;
    }

    private static bool CarriesTrack(Level level, BlockPos pos, DirectionAxis axis)
    {
        Direction across = axis == DirectionAxis.X ? Direction.South : Direction.East;
        return TrackBlock.RunsAlong(level.GetBlockState(pos.Above().Relative(across)), axis) ||
               TrackBlock.RunsAlong(level.GetBlockState(pos.Above().Relative(across.GetOpposite())), axis);
    }

    private static bool CanExtend(BlockState state, Direction side)
    {
        if (state.GetBlock() is GirderShaftBlock)
            return GirderShaftBlock.Reaches(state, side.Axis);
        if (state.GetBlock() is not GirderBlock)
            return false;
        return IsPole(state)
            ? side.Axis == DirectionAxis.Y
            : Reaches(state, side.Axis) || state.GetValue(AlongX) && state.GetValue(AlongZ);
    }

    private static bool Extend(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        float hitX, float hitY, float hitZ)
    {
        int longest = EquipmentSettings.AssistRange.Value;
        foreach (Direction side in PlacementAssist.SortByDistance(hitX, hitY, hitZ))
        {
            if (!CanExtend(state, side))
                continue;
            BlockPos last = pos;
            int count = 0;
            while (count < longest && CanExtend(level.GetBlockState(last.Relative(side)), side))
            {
                last = last.Relative(side);
                count++;
            }

            if (count < longest && level.GetBlockState(last.Relative(side)).GetMaterial().IsReplaceable())
                return PlacementAssist.Place(player, level, hand, last, side);
        }

        return false;
    }

    private static void AddShaft(Level level, BlockPos pos, BlockState state, Player player, ItemInstance held,
        Direction face)
    {
        DirectionAxis axis = state.GetValue(AlongX) || face.Axis == DirectionAxis.Z ? DirectionAxis.Z : DirectionAxis.X;
        level.SetBlock(pos, CreateMetalwork.GirderShaft.GetState(axis, state.GetValue(Top), state.GetValue(Bottom)),
            UpdateAll, false);
        level.PlaySound(null, pos, SoundType.NetheriteBlock.HitSound, SoundSource.Blocks, ShaftVolume,
            ShaftPitch, SoundRange);
        if (!player.Abilities.Instabuild)
            held.Shrink(1);
    }
}
