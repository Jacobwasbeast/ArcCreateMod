using System.Collections.Generic;
using ArcCreate.Decoration;
using ArcCreate.Settings;
using ArcCreate.Stock.Links;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Stock.Gauges;

public sealed class FactoryGaugeBlock : AttachedBlock, IEntityBlock, IStrippable
{
    private const double ExtraReach = 1.0;
    private const double Reach = 5.0;

    public FactoryGaugeBlock() : base(Material.Metal)
    {
        BlockEntity = true;
    }

    internal static bool BreakPanel(Level level, Player player, BlockPos pos, BlockState state, BlockEntity entity)
    {
        if (state.GetBlock() is not FactoryGaugeBlock block || entity is not FactoryGaugeBlockEntity gauge ||
            gauge.PanelCount < 2 || player.Pick(Reach + ExtraReach, 1.0f) is not { Type: HitResultType.Block } hit)
            return true;
        int slot = gauge.FindSlot((float)(hit.Location.X - pos.X), (float)(hit.Location.Y - pos.Y),
            (float)(hit.Location.Z - pos.Z));
        if (!gauge.Remove(slot))
            return true;
        if (!player.Abilities.Instabuild)
            PopResource(level, pos, new ItemInstance(block));
        gauge.ResendSoon();
        return false;
    }

    public BlockEntity NewBlockEntity(Level level, int data) => CreateGauges.GaugeType.Instantiate();

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool CanContainLiquid(BlockState state) => true;

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("powered", "false");
        identity.Set("waterlogged", "false");
    }

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => true;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return FindBoxes(state, levelSource, pos).Outline;
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
    }

    public override void GetOutlineAABBs(BlockState state, Level level, BlockPos pos, List<AABB> boxes)
    {
        FindBoxes(state, level, pos).AddOutlines(pos, boxes);
    }

    public override HitResult Clip(BlockState state, Level level, BlockPos pos, Vec3 from, Vec3 to)
    {
        return FindBoxes(state, level, pos).Clip(this, pos, from, to);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is FactoryGaugeBlockEntity gauge)
            for (int extra = gauge.PanelCount - 1; extra > 0; extra--)
                PopResource(level, pos, new ItemInstance(this));
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override bool TestUse() => true;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!SettingRights.MayChange(player) || level.GetBlockEntity(pos) is not FactoryGaugeBlockEntity gauge)
            return false;
        ItemInstance held = player.GetItemInHand(hand);
        if (gauge.GetPanel(gauge.FindSlot(hitX, hitY, hitZ)) is not { } panel)
            return held.GetItem() is not FactoryGaugeItem;
        if (held.GetItem() is LinkedItem && !panel.Item.IsEmpty())
            return false;
        if (!level.IsClientSide)
            GaugeUse.Click(panel, player, held);
        return true;
    }

    public bool Strip(Level level, BlockPos pos, BlockState state, Player player, float hitX, float hitY, float hitZ)
    {
        if (level.GetBlockEntity(pos) is not FactoryGaugeBlockEntity gauge)
            return false;
        int slot = gauge.FindSlot(hitX, hitY, hitZ);
        if (gauge.GetPanel(slot) != null && gauge.PanelCount == 1)
            return false;
        if (!gauge.Remove(slot))
            return true;
        WrenchItem.PlayRemoval(level, pos);
        if (!player.Abilities.Instabuild)
            player.Inventory.PlaceItemBackInInventory(level, new ItemInstance(this));
        return true;
    }

    protected override BoxSet GetBoxes(BlockState state) => GaugeSlots.GetBoxes(GaugeFrame.Of(state), 0);

    protected override Direction GetFloorFacing(LivingEntity placer) => placer.GetDirection().GetOpposite();

    protected override bool Holds(Level level, BlockPos pos, Direction side)
    {
        BlockPos support = pos.Relative(side);
        BlockState state = level.GetBlockState(support);
        if (state.GetMaterial() == Material.Air)
            return false;
        var boxes = new List<AABB>();
        state.GetBlock().AddCollisionAABBs(state, level, support, AABB.NewTemp(support.X, support.Y, support.Z,
            support.X + 1.0, support.Y + 1.0, support.Z + 1.0), boxes, null, false);
        return boxes.Count > 0;
    }

    private static BoxSet FindBoxes(BlockState state, LevelSource level, BlockPos pos)
    {
        return GaugeSlots.GetBoxes(GaugeFrame.Of(state),
            (level.GetBlockEntity(pos) as FactoryGaugeBlockEntity)?.Filled ?? 0);
    }
}
