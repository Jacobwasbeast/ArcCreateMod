using ArcCreate.Kinetics;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Blocks.Transport;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Levels;

namespace ArcCreate.Rails;

public sealed class ControllerRailBlock : BaseRailBlock, IWrenchable
{
    internal const int MaxPower = 15;
    private const double Still = 0.0001;

    private static readonly Rotation[] s_wrenched =
    {
        Rotation.Clockwise90, Rotation.Clockwise180, Rotation.Counterclockwise90
    };

    public ControllerRailBlock() : base(true)
    {
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Shape, RailShape.NorthSouth).SetValue(Power, 0)
            .SetValue(Backwards, false));
    }

    internal static AbstractProperty<bool> Backwards { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("backwards");

    internal static AbstractProperty<int> Power { get; } =
        (AbstractProperty<int>)IntegerProperty.Create("power", 0, MaxPower);

    private static EnumProperty<RailShape> Shape => PoweredRailBlock.Shape;

    internal static Direction GetPush(BlockState state)
    {
        RailShape shape = state.GetValue(Shape);
        bool isReversed = shape == RailShape.AscendingSouth || shape == RailShape.AscendingEast;
        return GetPush(shape, state.GetValue(Backwards) != isReversed);
    }

    internal static Direction GetPush(RailShape shape, bool isBackwards)
    {
        Direction pointed = StraightRails.GetPointed(shape);
        return isBackwards ? pointed.GetOpposite() : pointed;
    }

    public override AbstractProperty<RailShape> GetShapeProperty() => Shape;

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("waterlogged", "false");
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        Direction faced = placer.GetDirection();
        return DefaultBlockState
            .SetValue(Shape, faced.Axis == DirectionAxis.X ? RailShape.EastWest : RailShape.NorthSouth)
            .SetValue(Backwards, AxisMath.IsPositive(faced));
    }

    public override BlockState UpdateDir(Level level, BlockPos pos, BlockState state, bool forceUpdate)
    {
        if (level.IsClientSide || new BaseRailBlockRail(level, pos, state).CountPotentialConnections() == 0)
            return state;
        BlockState updated = base.UpdateDir(level, pos, state, forceUpdate);
        if (updated.GetValue(Shape) == state.GetValue(Shape))
            return updated;
        BlockState followed = FollowNeighbours(level, pos, state, updated);
        if (followed != updated)
            level.SetBlockAndUpdate(pos, followed);
        return followed;
    }

    public override void UpdateState(BlockState state, Level level, BlockPos pos, Block block)
    {
        int power = ControllerRailPower.Find(level, pos);
        if (state.GetValue(Power) != power)
            PlaceAndNotify(level, pos, state.SetValue(Power, power));
    }

    public override void OnMinecartPassed(Level level, BlockPos pos, BlockState state, Minecart minecart)
    {
        Direction push = GetPush(state);
        double speed = minecart.GetMaxSpeed() * state.GetValue(Power) / MaxPower;
        var furnace = minecart as MinecartFurnace;
        if (furnace != null)
        {
            furnace.PushX = push.StepX;
            furnace.PushZ = push.StepZ;
        }

        bool followsPush = minecart.Xd * push.StepX + minecart.Zd * push.StepZ >= 0.0 ||
                           minecart.Xd * minecart.Xd + minecart.Yd * minecart.Yd + minecart.Zd * minecart.Zd < Still;
        if (followsPush && speed > 0.0)
        {
            minecart.Xd = push.StepX * speed;
            minecart.Yd = 0.0;
            minecart.Zd = push.StepZ * speed;
            return;
        }

        StraightRails.Brake(pos, minecart);
        if (furnace == null)
            return;
        furnace.PushX = 0.0;
        furnace.PushZ = 0.0;
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        foreach (Rotation rotation in s_wrenched)
        {
            BlockState turned = Rotate(state, rotation);
            if (!IsStable(level, pos, turned))
                continue;
            PlaceAndNotify(level, pos, turned);
            return true;
        }

        if (IsStable(level, pos, state))
            PlaceAndNotify(level, pos, Flip(state));
        return true;
    }

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos) => state.GetValue(Power);

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        if (rotation == Rotation.None)
            return state;
        RailShape shape = StraightRails.Rotate(state.GetValue(Shape), rotation);
        BlockState rotated = state.SetValue(Shape, shape);
        return StraightRails.FlipsWhenRotated(shape, rotation) ? Flip(rotated) : rotated;
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        if (mirror.Type == MirrorType.None)
            return state;
        RailShape shape = StraightRails.Mirror(state.GetValue(Shape), mirror);
        BlockState mirrored = state.SetValue(Shape, shape);
        return StraightRails.FlipsWhenMirrored(shape, mirror) ? Flip(mirrored) : mirrored;
    }

    public override BlockState GetBlockState(int data) => DefaultBlockState;

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Shape, Power, Backwards }, 3);
    }

    private static BlockState Flip(BlockState state) => state.SetValue(Backwards, !state.GetValue(Backwards));

    private static BlockState FollowNeighbours(Level level, BlockPos pos, BlockState before, BlockState updated)
    {
        Direction pointed = StraightRails.GetPointed(updated.GetValue(Shape));
        if (StraightRails.GetPointed(before.GetValue(Shape)).Axis == pointed.Axis)
            return updated;
        foreach (Direction side in new[] { pointed.GetOpposite(), pointed })
        {
            BlockPos beside = pos.Relative(side);
            foreach (BlockPos next in new[] { beside, beside.Below(), beside.Above() })
            {
                BlockState other = level.GetBlockState(next);
                if (other.GetBlock() is ControllerRailBlock &&
                    StraightRails.GetPointed(other.GetValue(Shape)).Axis == side.Axis)
                    updated = updated.SetValue(Backwards, other.GetValue(Backwards));
            }
        }

        return updated;
    }

    private static bool IsStable(Level level, BlockPos pos, BlockState state)
    {
        RailShape shape = state.GetValue(Shape);
        return Supports(level, pos.Below()) &&
               (!shape.IsAscending() || Supports(level, pos.Relative(StraightRails.GetPointed(shape))));
    }

    private static bool Supports(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        return state.IsTopSolidBlocking() || IsExceptionForTopSolidBlocking(state.GetBlock());
    }

    private void PlaceAndNotify(Level level, BlockPos pos, BlockState state)
    {
        level.SetBlock(pos, state, UpdateAll, false);
        level.UpdateNeighborsAt(pos.Below(), this, false);
        if (state.GetValue(Shape).IsAscending())
            level.UpdateNeighborsAt(pos.Above(), this, false);
    }
}
