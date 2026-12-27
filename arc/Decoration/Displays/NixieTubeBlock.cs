using System.Collections.Generic;
using ArcCreate.Decoration.Metalwork;
using ArcCreate.Redstone;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Materials;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;
using ConsolesForever.Util.Text;
using GameItems = ConsolesForever.Items.Items;

namespace ArcCreate.Decoration.Displays;

public sealed class NixieTubeBlock : HorizontalBlock, IEntityBlock, IGirderFixture, IDustFixture
{
    private static readonly BoxSet s_floorX = new((9.0, 0.0, 5.0, 15.0, 12.0, 11.0),
        (1.0, 0.0, 5.0, 7.0, 12.0, 11.0));

    private static readonly BoxSet s_floorZ = new((5.0, 0.0, 9.0, 11.0, 12.0, 15.0),
        (5.0, 0.0, 1.0, 11.0, 12.0, 7.0));

    private static readonly BoxSet s_ceilingX = new((9.0, 4.0, 5.0, 15.0, 16.0, 11.0),
        (1.0, 4.0, 5.0, 7.0, 16.0, 11.0));

    private static readonly BoxSet s_ceilingZ = new((5.0, 4.0, 9.0, 11.0, 16.0, 15.0),
        (5.0, 4.0, 1.0, 11.0, 16.0, 7.0));

    private static readonly DirectionalBoxes s_wall = new((5.0, 0.0, 1.0, 11.0, 12.0, 7.0),
        (5.0, 0.0, 9.0, 11.0, 12.0, 15.0));

    public NixieTubeBlock(DyeColor color) : base(Material.Metal, Face, Facing)
    {
        Color = color;
        BlockEntity = true;
        RegisterDefaultState(StateDefinition.Any().SetValue(Face, TubeFace.Floor)
            .SetValue(Facing, Direction.North));
    }

    internal DyeColor Color { get; }

    private static EnumProperty<TubeFace> Face { get; } = new("double_face", typeof(TubeFace),
        new HashSet<TubeFace> { TubeFace.Floor, TubeFace.Wall, TubeFace.WallReversed, TubeFace.Ceiling });

    internal static TubeFace FaceOf(BlockState state) => state.GetValue(Face);

    internal static bool IsAlike(BlockState state, BlockState other)
    {
        return state.GetBlock() is NixieTubeBlock && other.GetBlock() is NixieTubeBlock &&
               FaceOf(state) == FaceOf(other) && FacingOf(state) == FacingOf(other);
    }

    internal static Direction GetReadingDirection(BlockState state)
    {
        TubeFace face = FaceOf(state);
        if (face == TubeFace.Wall)
            return Direction.Down;
        return face == TubeFace.WallReversed ? Direction.UP : FacingOf(state);
    }

    public bool ConnectsToDust(BlockState state, Direction direction) => true;

    public Direction GetGirderSide(BlockState state) => OutwardOf(state);

    internal static Direction OutwardOf(BlockState state)
    {
        TubeFace face = FaceOf(state);
        if (face == TubeFace.Floor)
            return Direction.UP;
        return face == TubeFace.Ceiling ? Direction.Down : FacingOf(state);
    }

    internal BlockState CopyPlace(BlockState from)
    {
        return DefaultBlockState.SetValue(Face, FaceOf(from)).SetValue(Facing, FacingOf(from));
    }

    public BlockEntity NewBlockEntity(Level level, int data) => CreateDisplays.NixieTubeType.Instantiate();

    public override int GetRenderLayer() => RenderLayers.Translucent;

    public override bool CanContainLiquid(BlockState state) => true;

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("waterlogged", "false");
    }

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override Item GetResource(BlockState state, Random random, int lootBonus)
    {
        return Item.ByBlock(CreateDisplays.NixieTubes[DyeColor.Orange.BlockData]);
    }

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return new ItemInstance(GetResource(state, level.Random, 0));
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        if (direction.Axis == DirectionAxis.Y)
            return DefaultBlockState.SetValue(Face, direction == Direction.UP ? TubeFace.Floor : TubeFace.Ceiling)
                .SetValue(Facing, placer.GetDirection().GetClockWise());
        Direction side = direction.GetCounterClockWise();
        Vec3 look = placer.GetViewVector(1.0f);
        bool isReversed = look.X * side.StepX + look.Z * side.StepZ > 0.0;
        return DefaultBlockState.SetValue(Face, isReversed ? TubeFace.WallReversed : TubeFace.Wall)
            .SetValue(Facing, direction);
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        base.OnPlace(level, pos, state);
        ShowSignal(level, pos);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (!level.IsClientSide)
            level.AddToTickNextTick(pos, this, 1);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random) => ShowSignal(level, pos);

    public override bool TestUse() => true;

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData)
    {
        ItemInstance held = tooltipData.ItemInstance;
        if (DyeItem.IsDye(held?.GetItem()))
            return StringId.TooltipsDye;
        return IsLabel(held) ? StringId.TooltipsUse : base.GetInteractTooltip(tooltipData);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (player.IsSneaking() || level.GetBlockEntity(pos) is not NixieTubeBlockEntity tube)
            return false;
        if (held.IsEmpty())
        {
            if (!tube.HasText)
                return false;
            if (!level.IsClientSide)
                tube.ShowSignal(level.GetBestNeighborSignal(pos));
            return true;
        }

        DyeColor color = DyeItem.GetColor(held.GetItem());
        if (color == null && !IsLabel(held))
            return false;
        if (level.IsClientSide)
            return true;
        if (color == null)
            NixieRow.ShowText(level, pos, held.GetHoverName());
        else
            NixieRow.Dye(level, pos, CreateDisplays.NixieTubes[color.BlockData]);
        return true;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    protected override BoxSet GetBoxes(BlockState state)
    {
        TubeFace face = FaceOf(state);
        bool isAlongX = FacingOf(state).Axis == DirectionAxis.X;
        if (face == TubeFace.Floor)
            return isAlongX ? s_floorX : s_floorZ;
        if (face == TubeFace.Ceiling)
            return isAlongX ? s_ceilingX : s_ceilingZ;
        return s_wall.Get(FacingOf(state));
    }

    internal static bool IsLabel(ItemInstance stack)
    {
        return stack?.GetItem() == GameItems.NameTag && stack.HasCustomHoverName();
    }

    private static void ShowSignal(Level level, BlockPos pos)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is NixieTubeBlockEntity { HasText: false } tube)
            tube.ShowSignal(level.GetBestNeighborSignal(pos));
    }
}
