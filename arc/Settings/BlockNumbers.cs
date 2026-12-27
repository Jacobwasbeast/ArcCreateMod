using System;
using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Settings;

internal static class BlockNumbers
{
    private const float ClickVolume = 0.25f;
    private const float ClickPitch = 2.0f;
    private const float ChimeVolume = 0.03f;
    private const float ChimePitch = 1.125f;
    private const float SoundRange = 16.0f;

    internal static Identifier Channel { get; } = new(CreateMod.Id, "number");

    internal static event Action<Player, BlockPos> Opening;

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Channel, (server, player, handler, buffer, sender) =>
            Change(player, buffer.ReadBlockPos(), buffer.ReadVarInt(), buffer.ReadBoolean()));
    }

    internal static PacketByteBuf Write(BlockPos pos, int value, bool isForGroup)
    {
        return PacketByteBufs.Create().WriteBlockPos(pos).WriteVarInt(value).WriteBoolean(isForGroup);
    }

    internal static InteractionResult Use(Player player, Level level, InteractionHand hand, HitResult hit)
    {
        if (FindOpened(player, level, hand, hit) == null)
            return InteractionResult.Pass;
        if (level.IsClientSide)
            Opening?.Invoke(player, hit.AsBlockPos);
        return InteractionResult.Success;
    }

    internal static INumbered FindOpened(Player player, LevelSource level, InteractionHand hand, HitResult hit)
    {
        if (!SettingRights.MayChange(player) || Find(player, level, hit) is not { } numbered)
            return null;
        if (numbered is INumberedFilter)
            return player.IsSneaking() && player.GetItemInHand(hand).GetItem() is not WrenchItem ? numbered : null;
        return player.IsSneaking() ? null : numbered;
    }

    internal static bool CanSee(Entity viewer, INumbered numbered)
    {
        return !numbered.NeedsWrench ||
               viewer is Player player && player.GetMainHandItem().GetItem() is WrenchItem;
    }

    private static INumbered Find(Player player, LevelSource level, HitResult hit)
    {
        if (hit is not { Type: HitResultType.Block } ||
            level.GetBlockEntity(hit.AsBlockPos) is not INumbered numbered ||
            !CanSee(player, numbered) || !SettingRights.Owns(player, numbered) ||
            numbered.FindNumberSlot(hit.Direction) is not { } slot)
            return null;
        BlockPos pos = hit.AsBlockPos;
        return slot.Contains((float)(hit.Location.X - pos.X), (float)(hit.Location.Y - pos.Y),
            (float)(hit.Location.Z - pos.Z))
            ? numbered
            : null;
    }

    private static void Change(Player player, BlockPos pos, int value, bool isForGroup)
    {
        Level level = player.Level;
        if (!SettingRights.MayChange(player, pos) || level.GetBlockEntity(pos) is not INumbered numbered ||
            !SettingRights.Owns(player, numbered))
            return;
        var members = new List<INumbered>();
        if (isForGroup && numbered is INumberedGroup group)
            group.CollectGroup(members);
        else
            members.Add(numbered);
        Set(level, pos, members, value);
    }

    internal static void Set(Level level, BlockPos pos, List<INumbered> changed, int value)
    {
        changed.RemoveAll(member => !member.Number.Set(value));
        if (changed.Count == 0)
            return;
        foreach (INumbered member in changed)
        {
            member.OnNumberChanged();
            member.Sync();
            var entity = (BlockEntity)member;
            level.BlockEntityChanged(entity.GetBlockPos(), entity);
        }

        level.PlaySound(null, pos, SoundEvents.ItemframeAddItem, SoundSource.Blocks, ClickVolume, ClickPitch,
            SoundRange);
        level.PlaySound(null, pos, SoundEvents.NoteIronXylophone, SoundSource.Blocks, ChimeVolume, ChimePitch,
            SoundRange);
    }
}
