using System;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Settings;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Redstone.Detectors;

internal static class ThresholdChannel
{
    internal static event Action<Player, BlockPos> Opening;

    internal static Identifier Id { get; } = new(CreateMod.Id, "threshold");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Id, (server, player, handler, buffer, sender) =>
            Change(player, buffer.ReadBlockPos(), ThresholdSettings.Read(buffer)));
    }

    internal static PacketByteBuf Write(BlockPos pos, ThresholdSettings settings)
    {
        return settings.Write(PacketByteBufs.Create().WriteBlockPos(pos));
    }

    internal static void Open(Player player, BlockPos pos) => Opening?.Invoke(player, pos);

    private static void Change(Player player, BlockPos pos, ThresholdSettings settings)
    {
        if (SettingRights.MayChange(player, pos) &&
            player.Level.GetBlockEntity(pos) is ThresholdSwitchBlockEntity threshold)
            threshold.Configure(settings);
    }
}
