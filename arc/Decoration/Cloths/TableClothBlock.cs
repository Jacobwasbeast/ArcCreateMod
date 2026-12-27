using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util;
using ConsolesForever.Util.Text;

namespace ArcCreate.Decoration.Cloths;

public sealed class TableClothBlock : BoxedBlock, IEntityBlock
{
    private static readonly BoxSet s_shape = new((-1.0, -9.0, -1.0, 17.0, 1.0, 17.0));
    private static readonly BoxSet s_top = new((0.0, 0.0, 0.0, 16.0, 1.0, 16.0));

    public TableClothBlock(Material material) : base(material)
    {
        BlockEntity = true;
    }

    public BlockEntity NewBlockEntity(Level level, int data) => CreateCloths.TableClothType.Instantiate();

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        s_top.AddCollisions(this, pos, entityBox, collidingBoxes);
    }

    public override bool ShouldRenderFace(BlockState state, LevelSource levelSource, BlockPos pos,
        Direction direction)
    {
        return levelSource.GetBlockState(pos.Relative(direction)).GetBlock() is not TableClothBlock &&
               base.ShouldRenderFace(state, levelSource, pos, direction);
    }

    public override bool TestUse() => true;

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData)
    {
        return tooltipData.ItemInstance is { } held && !held.IsEmpty()
            ? StringId.TooltipsUse
            : base.GetInteractTooltip(tooltipData);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (direction == Direction.Down || player.IsSneaking() || !player.Abilities.MayBuild ||
            level.GetBlockEntity(pos) is not TableClothBlockEntity cloth)
            return false;
        if (held.GetItem() is BlockItem { Block: TableClothBlock })
        {
            if (PlacementAssist.FindFree(level, pos, DirectionAxis.Y, hitX, hitY, hitZ) is { } side)
                PlacementAssist.Place(player, level, hand, pos, side);
            return true;
        }

        if (held.IsEmpty() && cloth.Items.Count == 0)
            return false;
        if (level.IsClientSide)
            return true;
        if (held.IsEmpty())
            cloth.TakeLast(player, hand);
        else
            cloth.Lay(player, held);
        return true;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is TableClothBlockEntity cloth)
            foreach (ItemInstance item in cloth.Items)
                PopResource(level, pos, item);
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    protected override BoxSet GetBoxes(BlockState state) => s_shape;
}
