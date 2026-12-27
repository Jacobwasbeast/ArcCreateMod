using ArcCreate.Belts;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Sounds;

namespace ArcCreate.Logistics.Tunnels;

public sealed class BrassTunnelBlock : TunnelBlock
{
    private const float PickupVolume = 0.2f;
    private const float SettingVolume = 0.25f;
    private const float SettingPitch = 0.1f;
    private const float SoundRange = 16.0f;

    internal BrassTunnelBlock() : base(BeltCasing.Brass)
    {
    }

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.BrassTunnelType.Instantiate();

    public override IWorldlyContainer GetContainer(BlockState state, Level level, BlockPos pos)
    {
        return level.GetBlockEntity(pos) is BrassTunnelBlockEntity { Distributes: true } tunnel
            ? tunnel.Container
            : base.GetContainer(state, level, pos);
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return player.GetMainHandItem().GetItem() is not WrenchItem;
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!player.Abilities.MayBuild || held.GetItem() is WrenchItem ||
            level.GetBlockEntity(pos) is not BrassTunnelBlockEntity tunnel)
            return false;
        if (BrassTunnelSlots.Find(state, direction) is { } slot && slot.Contains(hitX, hitY, hitZ))
        {
            if (level.IsClientSide)
                return true;
            tunnel.SetFilter(direction, held);
            PlaySetting(level, pos);
            return true;
        }

        if (tunnel.Distributes && BrassTunnelSlots.IsMode(direction, hitX, hitZ))
        {
            tunnel.ChangeMode(player.IsSneaking() ? -1 : 1);
            if (level.IsClientSide)
                player.DisplayClientMessage(tunnel.Mode.Key, true);
            else
                PlaySetting(level, pos);
            return true;
        }

        if (!held.IsEmpty() || !tunnel.HasHeldItems)
            return false;
        if (level.IsClientSide)
            return true;
        tunnel.GiveItems(player);
        level.PlaySound(null, pos, SoundEvents.ItemPickup, SoundSource.Players, PickupVolume,
            1.0f + level.Random.NextFloat(), SoundRange);
        return true;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is BrassTunnelBlockEntity tunnel)
            tunnel.DropItem();
        base.OnRemove(level, pos, state);
    }

    private static void PlaySetting(Level level, BlockPos pos)
    {
        level.PlaySound(null, pos, SoundEvents.ItemframeAddItem, SoundSource.Blocks, SettingVolume, SettingPitch,
            SoundRange);
    }
}
