using ArcCreate.Contraptions;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Decoration.Doors;

public sealed class SlidingDoorBlock : DoorBlock, IEntityBlock, IWrenchable
{
    private const int OpenFlags = UpdateClients | UpdateImmediate;
    private const int PropertyCount = 6;

    public static readonly AbstractProperty<bool> Shown = (AbstractProperty<bool>)BooleanProperty.Create("visible");

    public SlidingDoorBlock(bool folds) : base(Material.Metal)
    {
        Folds = folds;
        BlockEntity = true;
        StoresAllStates = true;
        RegisterDefaultState(DefaultBlockState.SetValue(Shown, true));
    }

    internal bool Folds { get; }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Half, Facing, Open, Hinge, Powered, Shown },
            PropertyCount);
    }

    public BlockEntity NewBlockEntity(Level level, int data)
    {
        return IsUpperFromData(data) ? null : CreateDoors.SlidingDoorType.Instantiate();
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override BlockState FillVirtualBlockStateProperties(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return state;
    }

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return !state.GetValue(Open) && (state.GetValue(Shown) || levelSource is ContraptionLevel)
            ? base.GetShape(state, levelSource, pos)
            : SlidingDoorShapes.Get(state.GetValue(Facing), state.GetValue(Hinge), Folds);
    }

    public override bool MayPlace(Level level, BlockPos pos)
    {
        return pos.Y < Level.MaxBuildHeight - 1 && IsFree(level, pos) && IsFree(level, pos.Above());
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        level.AddToTickNextTick(pos, this, 1);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random) => Power(level, pos, state);

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        BlockState other = level.GetBlockState(GetOther(pos, state));
        if (other.GetBlock() != this || other.GetValue(Half) == state.GetValue(Half))
            level.RemoveBlock(pos);
        else if (block != this && !level.HasTickNextTick(pos, this))
            Power(level, pos, state);
    }

    public override bool TestUse() => true;

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData)
    {
        return tooltipData.UseBlock || tooltipData.UseItemOnBlock
            ? StringId.TooltipsUse
            : base.GetInteractTooltip(tooltipData);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!level.IsClientSide)
            Toggle(level, pos, state);
        return true;
    }

    public override void SetOpen(Level level, BlockPos pos, bool open)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() != this || state.GetValue(Open) == open)
            return;
        state = WithOpen(state, open);
        Change(level, pos, state, OpenFlags);
        BlockPos besidePos = GetBeside(pos, state);
        if (IsPair(state, level.GetBlockState(besidePos)))
            SetOpen(level, besidePos, open);
        PlaySound(level, pos, open);
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        if (face.Axis != DirectionAxis.Y)
            return false;
        Change(level, pos, state.SetValue(Facing, state.GetValue(Facing).GetClockWise()), UpdateAll);
        return true;
    }

    public override Item GetResource(BlockState state, Random random, int lootBonus) => Item.ByBlock(this);

    internal void Show(Level level, BlockPos pos, BlockState state)
    {
        Change(level, pos, state.SetValue(Shown, true), UpdateAll);
    }

    private static BlockState WithOpen(BlockState state, bool open)
    {
        state = state.SetValue(Open, open);
        return open ? state.SetValue(Shown, false) : state;
    }

    private static bool IsFree(Level level, BlockPos pos)
    {
        return level.GetBlockState(pos).GetBlock().MayReplaceWithPlace(level, pos);
    }

    private static BlockPos GetOther(BlockPos pos, BlockState state)
    {
        return state.GetValue(Half) == Lower ? pos.Above() : pos.Below();
    }

    internal static BlockPos GetBeside(BlockPos pos, BlockState state)
    {
        Direction facing = state.GetValue(Facing);
        return pos.Relative(state.GetValue(Hinge) == Left ? facing.GetClockWise() : facing.GetCounterClockWise());
    }

    private void Toggle(Level level, BlockPos pos, BlockState state)
    {
        bool open = !state.GetValue(Open);
        state = WithOpen(state, open);
        Change(level, pos, state, OpenFlags);
        BlockPos besidePos = GetBeside(pos, state);
        BlockState beside = level.GetBlockState(besidePos);
        if (IsPair(state, beside))
            Toggle(level, besidePos, beside);
        else if (open)
            PlaySound(level, pos, true);
    }

    private void Power(Level level, BlockPos pos, BlockState state)
    {
        bool powered = IsPowered(level, pos, state);
        if (level.IsClientSide || powered == state.GetValue(Powered))
            return;
        bool changes = powered != state.GetValue(Open);
        state = WithOpen(state, powered).SetValue(Powered, powered);
        if (changes)
        {
            PlaySound(level, pos, powered);
            BlockPos besidePos = GetBeside(pos, state);
            BlockState beside = level.GetBlockState(besidePos);
            if (IsPair(state, beside))
                Change(level, besidePos, WithOpen(beside, powered).SetValue(Powered, powered), UpdateClients);
        }

        Change(level, pos, state, UpdateClients);
    }

    private bool IsPowered(Level level, BlockPos pos, BlockState state)
    {
        BlockPos besidePos = GetBeside(pos, state);
        return IsPair(state.Cycle(Open), level.GetBlockState(besidePos)) && HasSignal(level, besidePos, state) ||
               HasSignal(level, pos, state);
    }

    private static bool HasSignal(Level level, BlockPos pos, BlockState state)
    {
        return level.HasNeighborSignal(pos) || level.HasNeighborSignal(GetOther(pos, state));
    }

    internal bool IsPair(BlockState state, BlockState other)
    {
        return other.GetBlock() == this && other.GetValue(Hinge) != state.GetValue(Hinge) &&
               other.GetValue(Facing) == state.GetValue(Facing) && other.GetValue(Open) != state.GetValue(Open) &&
               other.GetValue(Half) == state.GetValue(Half);
    }

    private void Change(Level level, BlockPos pos, BlockState state, int flags)
    {
        BlockPos otherPos = GetOther(pos, state);
        level.SetBlock(pos, state, flags, false);
        if (level.GetBlockState(otherPos).GetBlock() == this)
            level.SetBlock(otherPos, state.SetValue(Half, state.GetValue(Half) == Lower ? Upper : Lower), flags,
                false);
    }

    private void PlaySound(Level level, BlockPos pos, bool open)
    {
        level.LevelEvent(null, open ? GetOpenSound() : GetCloseSound(), pos, 0);
    }
}
