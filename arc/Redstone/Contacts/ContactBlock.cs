using ArcCreate.Contraptions.Elevators;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Redstone.Contacts;

public sealed class ContactBlock : TurnableBlock, IDustFixture
{
    private const int FullSignal = 15;
    private const int PoweredBit = 8;

    public ContactBlock() : base(Material.Stone)
    {
        RegisterDefaultState(DefaultBlockState.SetValue(Powered, false));
    }

    private static AbstractProperty<bool> Powered { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("powered");

    internal static BlockState SetPowered(BlockState state, bool isPowered) => state.SetValue(Powered, isPowered);

    internal static bool IsPowered(BlockState state) => state.GetValue(Powered);

    internal static bool IsTouched(LevelSource level, BlockPos pos, Direction side)
    {
        BlockState state = level.GetBlockState(pos.Relative(side));
        return state.GetBlock() is ContactBlock or ElevatorContactBlock && FacingOf(state) == side.GetOpposite();
    }

    public override bool IsCubeShaped(BlockState state) => true;

    public override bool IsSolidRender(BlockState state) => true;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => BlockFaceShape.Solid;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Facing, Powered }, 2);
    }

    public override BlockState GetBlockState(int data)
    {
        return SetPowered(base.GetBlockState(data & PoweredBit - 1), (data & PoweredBit) != 0);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state)
    {
        return base.ConvertBlockStateToLegacyData(state) | (state.GetValue(Powered) ? PoweredBit : 0);
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        Direction behind = direction.GetOpposite();
        Direction facing = placer.IsSneaking() || IsTouched(level, pos, behind)
            ? behind
            : Direction.GetNearestLookingDirection(placer).GetOpposite();
        BlockState placed = SetPowered(DefaultBlockState.SetValue(Facing, facing), IsTouched(level, pos, facing));
        return ElevatorContactBlock.IsColumn(level, pos, facing) ? ElevatorContactBlock.Replace(placed) : placed;
    }

    public override bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        if (!base.Turn(level, pos, state, face, player))
            return false;
        BlockState turned = level.GetBlockState(pos);
        if (ElevatorContactBlock.IsColumn(level, pos, FacingOf(turned)))
            level.SetBlockAndUpdate(pos, ElevatorContactBlock.Replace(turned));
        return true;
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        base.OnPlace(level, pos, state);
        Refresh(level, pos, state);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (fromPos == pos.Relative(FacingOf(state)))
            Refresh(level, pos, state);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        Refresh(level, pos, state);
    }

    public override bool IsSignalSource(BlockState state) => true;

    public override int GetSignal(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        return state.GetValue(Powered) && direction != FacingOf(state).GetOpposite() ? FullSignal : 0;
    }

    public bool ConnectsToDust(BlockState state, Direction direction) => direction != FacingOf(state).GetOpposite();

    private static void Refresh(Level level, BlockPos pos, BlockState state)
    {
        bool isTouched = IsTouched(level, pos, FacingOf(state));
        if (!level.IsClientSide && state.GetValue(Powered) != isTouched)
            level.SetBlockAndUpdate(pos, SetPowered(state, isTouched));
    }
}
