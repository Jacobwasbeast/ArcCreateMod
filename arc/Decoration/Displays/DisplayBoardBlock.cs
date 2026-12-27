using System.Collections.Generic;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Materials;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;

namespace ArcCreate.Decoration.Displays;

public sealed class DisplayBoardBlock : HorizontalKineticBlock
{
    private const int LongestRow = 1000;
    private const int UpBit = 4;
    private const int DownBit = 8;
    private const float EdgeInset = 0.125f;

    private static readonly DirectionalBoxes s_shape = new((0.0, 3.0, 0.0, 16.0, 13.0, 16.0));

    public DisplayBoardBlock() : base(Material.Metal)
    {
        RegisterDefaultState(DefaultBlockState.SetValue(Up, false).SetValue(Down, false));
    }

    internal override (float From, float To) SpinRing => (0.75f, 0.85f);

    public override CogSize Cog => CogSize.Small;

    private static AbstractProperty<bool> Up { get; } = (AbstractProperty<bool>)BooleanProperty.Create("up");
    private static AbstractProperty<bool> Down { get; } = (AbstractProperty<bool>)BooleanProperty.Create("down");

    internal static Direction GetLeft(BlockState state) => FacingOf(state).GetClockWise();

    internal static bool IsJoinedUp(BlockState state) => state.GetBlock() is DisplayBoardBlock && state.GetValue(Up);

    internal static bool IsJoinedDown(BlockState state)
    {
        return state.GetBlock() is DisplayBoardBlock && state.GetValue(Down);
    }

    internal static bool IsTop(BlockState state) => state.GetBlock() is DisplayBoardBlock && !state.GetValue(Up);

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateDisplays.DisplayBoardType.Instantiate();

    public override bool HasShaftTowards(BlockState state, Direction face) => false;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { FacingProperty, Up, Down }, 3);
    }

    public override BlockState GetBlockState(int data)
    {
        return base.GetBlockState(data & UpBit - 1).SetValue(Up, (data & UpBit) != 0)
            .SetValue(Down, (data & DownBit) != 0);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state)
    {
        return base.ConvertBlockStateToLegacyData(state) | (state.GetValue(Up) ? UpBit : 0) |
               (state.GetValue(Down) ? DownBit : 0);
    }

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("waterlogged", "false");
    }

    public override bool CanContainLiquid(BlockState state) => true;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return s_shape.Get(FacingOf(state)).Outline;
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        s_shape.Get(FacingOf(state)).AddCollisions(this, pos, entityBox, collidingBoxes);
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        BlockState against = level.GetBlockState(pos.Relative(direction.GetOpposite()));
        BlockState state = against.GetBlock() == this && !placer.IsSneaking()
            ? DefaultBlockState.SetValue(FacingProperty, FacingOf(against))
            : base.GetStateForPlacement(level, pos, direction, hitX, hitY, hitZ, auxValue, placer);
        return Join(level, pos, state);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (!level.IsClientSide)
            Rejoin(level, pos, state);
    }

    protected override void OnTurned(Level level, BlockPos pos, BlockState state) => Rejoin(level, pos, state);

    public override bool TestUse() => true;

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData)
    {
        ItemInstance held = tooltipData.ItemInstance;
        if (DyeItem.IsDye(held?.GetItem()))
            return StringId.TooltipsDye;
        return WrittenLabel.Is(held) ? StringId.TooltipsUse : base.GetInteractTooltip(tooltipData);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (player.IsSneaking())
            return false;
        ItemInstance held = player.GetItemInHand(hand);
        if (held.GetItem() == Item.ByBlock(this))
            return Extend(level, pos, state, player, hand, hitX, hitY, hitZ);
        if ((level.GetBlockEntity(pos) as DisplayBoardBlockEntity)?.FindController() is not { } board)
            return false;
        int line = board.GetLineAt(pos.Y + hitY - direction.StepY * EdgeInset);
        DyeColor color = DyeItem.GetColor(held.GetItem());
        if (color != null)
        {
            if (!level.IsClientSide)
                board.Dye(line, color);
            return true;
        }

        if (!board.IsRunning || !held.IsEmpty() && !WrittenLabel.Is(held))
            return false;
        if (level.IsClientSide)
            return true;
        if (held.IsEmpty())
            board.ShowLabel(line, "");
        else
            foreach (string text in WrittenLabel.ReadLines(held))
                board.ShowLabel(line++, text);
        return true;
    }

    private static bool Extend(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        float hitX, float hitY, float hitZ)
    {
        Direction side = PlacementAssist.FindFree(level, pos, FacingOf(state).Axis, hitX, hitY, hitZ);
        return side != null && player.Abilities.MayBuild &&
               PlacementAssist.Place(player, level, hand, pos, side);
    }

    private static bool IsAlike(BlockState state, BlockState other)
    {
        return other.GetBlock() == state.GetBlock() && FacingOf(state) == FacingOf(other);
    }

    private static void Rejoin(Level level, BlockPos pos, BlockState state)
    {
        BlockState joined = Join(level, pos, state);
        if (joined != state)
            level.SetBlock(pos, joined, UpdateAll, false);
    }

    private static BlockState Join(Level level, BlockPos pos, BlockState state)
    {
        return state.SetValue(Up, IsRowMatched(level, pos, state, Direction.UP))
            .SetValue(Down, IsRowMatched(level, pos, state, Direction.Down));
    }

    private static bool IsRowMatched(Level level, BlockPos pos, BlockState state, Direction towards)
    {
        Direction left = GetLeft(state);
        return IsAlike(state, level.GetBlockState(pos.Relative(towards))) &&
               IsRowMatched(level, pos, state, towards, left) &&
               IsRowMatched(level, pos, state, towards, left.GetOpposite());
    }

    private static bool IsRowMatched(Level level, BlockPos pos, BlockState state, Direction towards, Direction along)
    {
        for (int i = 0; i < LongestRow; i++)
        {
            pos = pos.Relative(along);
            if (!level.HasChunkAt(pos))
                return true;
            bool isHere = IsAlike(state, level.GetBlockState(pos));
            if (isHere != IsAlike(state, level.GetBlockState(pos.Relative(towards))))
                return false;
            if (!isHere)
                return true;
        }

        return true;
    }
}
