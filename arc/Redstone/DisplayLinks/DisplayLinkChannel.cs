using System;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Settings;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Nbt;

namespace ArcCreate.Redstone.DisplayLinks;

internal static class DisplayLinkChannel
{
    internal static event Action<Player, BlockPos> Opening;

    internal static Identifier Id { get; } = new(CreateMod.Id, "display_link");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Id, (server, player, handler, buffer, sender) =>
            Change(player, buffer.ReadBlockPos(), buffer.ReadString(), buffer.ReadNbt(), buffer.ReadInt()));
    }

    internal static PacketByteBuf Write(BlockPos pos, string source, CompoundTag settings, int line)
    {
        return PacketByteBufs.Create().WriteBlockPos(pos).WriteString(source).WriteNbt(settings).WriteInt(line);
    }

    internal static void Open(Player player, BlockPos pos) => Opening?.Invoke(player, pos);

    private static void Change(Player player, BlockPos pos, string source, CompoundTag settings, int line)
    {
        if (settings != null && SettingRights.MayChange(player, pos) &&
            player.Level.GetBlockEntity(pos) is DisplayLinkBlockEntity link)
            link.Configure(source, settings, line);
    }
}
