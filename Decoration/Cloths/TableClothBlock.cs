using System.Collections.Generic;
using ArcCreate.Advancements;
using ArcCreate.Stock.Requesters;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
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
    private const string BuyPrompt = "tooltip.arccreate.shop_buy";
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
        if (tooltipData.Level.GetBlockEntity(tooltipData.BlockPos) is TableClothBlockEntity { Shop.IsOpen: true })
            return BuyPrompt;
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

        if (held.IsEmpty() && cloth.Items.Count == 0 && !cloth.Shop.IsOpen)
            return false;
        if (level.IsClientSide)
            return true;
        if (cloth.Shop.IsOpen)
            cloth.Shop.Sell(player);
        else if (held.IsEmpty())
            cloth.TakeLast(player, hand);
        else
            cloth.Lay(player, held);
        return true;
    }

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        base.SetPlacedBy(level, pos, state, placer, itemInstance);
        if (!level.IsClientSide && placer is Player player && ProgrammedOrder.Read(itemInstance) is { } programmed &&
            level.GetBlockEntity(pos) is TableClothBlockEntity cloth)
        {
            cloth.OpenShop(programmed.Place(cloth, player), player.GetUUID(), player.GetDirection().GetOpposite());
            LogisticsAdvancements.TableClothShop.AwardTo(player);
        }
    }

    public override void SpawnResources(Level level, BlockPos pos, BlockState state, float chance, int lootBonus)
    {
        if (level.GetBlockEntity(pos) is not TableClothBlockEntity { Shop: { IsOpen: true } shop })
            base.SpawnResources(level, pos, state, chance, lootBonus);
        else if (!level.IsClientSide && level.Random.NextFloat() <= chance)
            PopResource(level, pos, shop.MakeItem(this));
    }

    public override void PlayerDestroy(Level level, Player player, BlockPos pos, BlockState state,
        BlockEntity blockEntity, ItemInstance tool)
    {
        if (blockEntity is not TableClothBlockEntity { Shop: { IsOpen: true } shop })
        {
            base.PlayerDestroy(level, player, pos, state, blockEntity, tool);
            return;
        }

        player.CauseFoodExhaustion(FoodConstants.ExhaustionMine());
        PopResource(level, pos, shop.MakeItem(this));
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is TableClothBlockEntity cloth)
            foreach (ItemInstance item in cloth.Items)
                PopResource(level, pos, item);
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    internal static AABB Outline => s_shape.Outline;

    protected override BoxSet GetBoxes(BlockState state) => s_shape;
}
