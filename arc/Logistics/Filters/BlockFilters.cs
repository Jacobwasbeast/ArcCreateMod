using Arc.Api.BlockEntities;
using ArcCreate.Deployers;
using ArcCreate.Notices;
using ArcCreate.Settings;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Logistics.Filters;

internal static class BlockFilters
{
    private const string InvalidKey = "create.logistics.filter.invalid_item";
    private const float Volume = 0.25f;
    private const float Pitch = 0.1f;
    private const float DenyPitch = 0.5f;
    private const float SoundRange = 16.0f;

    internal static InteractionResult Use(Player player, Level level, InteractionHand hand, HitResult hit)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (FindOpened(player, level, hand, hit) is not { } filtered)
            return InteractionResult.Pass;
        if (level.IsClientSide)
            return InteractionResult.Success;
        BlockPos pos = hit.AsBlockPos;
        if (filtered is ISelectiveFilter selective && !selective.AllowsFilter(held))
        {
            PlayerNotice.Tell(player, InvalidKey);
            level.PlaySound(null, pos, SoundEvents.NoteBass, SoundSource.Blocks, 1.0f, DenyPitch, SoundRange);
            return InteractionResult.Success;
        }

        filtered.FindFilter(hit.Direction).Set(held);
        filtered.OnFilterChanged();
        level.BlockEntityChanged(pos, (BlockEntity)filtered);
        filtered.Sync();
        level.PlaySound(null, pos, SoundEvents.ItemframeAddItem, SoundSource.Blocks, Volume, Pitch, SoundRange);
        return InteractionResult.Success;
    }

    internal static IFiltered FindOpened(Player player, LevelSource level, InteractionHand hand, HitResult hit)
    {
        return player.IsSneaking() || !SettingRights.MayChange(player) ||
               player.GetItemInHand(hand).GetItem() is WrenchItem
            ? null
            : Find(player, level, hit);
    }

    private static IFiltered Find(Player player, LevelSource level, HitResult hit)
    {
        if (hit is not { Type: HitResultType.Block } ||
            level.GetBlockEntity(hit.AsBlockPos) is not IFiltered filtered ||
            filtered.FindFilterSlot(hit.Direction) is not { } slot)
            return null;
        BlockPos pos = hit.AsBlockPos;
        return player is DeployerPlayer || slot.Contains((float)(hit.Location.X - pos.X),
            (float)(hit.Location.Y - pos.Y), (float)(hit.Location.Z - pos.Z))
            ? filtered
            : null;
    }
}
