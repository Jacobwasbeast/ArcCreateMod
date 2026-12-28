using System.Collections.Generic;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Server.Players;
using ConsolesForever.Sounds;

namespace ArcCreate.Equipment.Backtanks;

public sealed class BacktankBlock : HorizontalKineticBlock
{
    private const double Low = 3.0 / 16.0;
    private const double High = 13.0 / 16.0;
    private const double Top = 12.0 / 16.0;
    private const double ShaftLow = 5.0 / 16.0;
    private const double ShaftHigh = 11.0 / 16.0;
    private const float EquipVolume = 0.75f;

    private static readonly AABB s_outline = AABB.NewPermanent(Low, 0.0, Low, High, 1.0, High);
    private static readonly AABB s_tank = AABB.NewPermanent(Low, 0.0, Low, High, Top, High);
    private static readonly AABB s_shaft = AABB.NewPermanent(ShaftLow, Top, ShaftLow, ShaftHigh, 1.0, ShaftHigh);

    public BacktankBlock() : base(Material.Metal)
    {
    }

    internal BacktankItem Worn { get; set; }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override DirectionAxis GetRotationAxis(BlockState state) => DirectionAxis.Y;

    public override bool HasShaftTowards(BlockState state, Direction face) => face == Direction.UP;

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateBacktanks.BacktankType.Instantiate();

    public override bool CanContainLiquid(BlockState state) => true;

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("waterlogged", "false");
    }

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => s_outline;

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        AddCollisionAABB(pos, entityBox, collidingBoxes, s_tank);
        AddCollisionAABB(pos, entityBox, collidingBoxes, s_shaft);
    }

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos)
    {
        return level.GetBlockEntity(pos) is BacktankBlockEntity tank ? tank.ComparatorOutput : 0;
    }

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        base.SetPlacedBy(level, pos, state, placer, itemInstance);
        if (!level.IsClientSide && level.GetBlockEntity(pos) is BacktankBlockEntity tank)
            tank.Fill(itemInstance);
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player) => CanEquip(player);

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!CanEquip(player))
            return false;
        if (level.IsClientSide)
            return true;
        if (player is not ServerPlayer { Connection: not null })
            return false;
        level.PlaySound(null, pos, SoundEvents.ItemPickup, SoundSource.Players, EquipVolume, 1.0f,
            EquipmentSounds.Range);
        player.SetItemSlot(EquipmentSlot.Chest, GetCloneItemInstance(level, pos, state));
        level.DestroyBlock(pos, false);
        return true;
    }

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return level.GetBlockEntity(pos) is BacktankBlockEntity tank ? tank.MakeItem(this) : new ItemInstance(Worn);
    }

    public override void SpawnResources(Level level, BlockPos pos, BlockState state, float chance, int lootBonus)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is BacktankBlockEntity tank &&
            level.Random.NextFloat() <= chance)
            PopResource(level, pos, tank.MakeItem(this));
    }

    public override void PlayerDestroy(Level level, Player player, BlockPos pos, BlockState state,
        BlockEntity blockEntity, ItemInstance tool)
    {
        base.PlayerDestroy(level, player, pos, state, blockEntity, tool);
        if (blockEntity is BacktankBlockEntity tank)
            PopResource(level, pos, tank.MakeItem(this));
    }

    private static bool CanEquip(Player player)
    {
        return !player.IsSneaking() && player.GetMainHandItem().GetItem() is not BlockItem &&
               player.GetItemSlot(EquipmentSlot.Chest).IsEmpty();
    }
}
