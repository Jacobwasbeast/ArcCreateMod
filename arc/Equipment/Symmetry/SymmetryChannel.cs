using System.Collections.Generic;
using Arc.Api.Networking;
using Arc.Api.Util;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Players;

namespace ArcCreate.Equipment.Symmetry;

internal static class SymmetryChannel
{
    internal static Identifier Settings { get; } = new(CreateMod.Id, "symmetry_wand");
    internal static Identifier Effect { get; } = new(CreateMod.Id, "symmetry_effect");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Settings, (server, player, handler, buffer, sender) =>
        {
            var hand = (InteractionHand)buffer.ReadVarInt();
            if (MirrorKind.Find(buffer.ReadString()) is { } kind)
                SymmetryWandItem.Configure(player, hand, kind, buffer.ReadVarInt());
        });
    }

    internal static PacketByteBuf Write(InteractionHand hand, MirrorKind kind, int orientation)
    {
        return PacketByteBufs.Create().WriteVarInt((int)hand).WriteString(kind.Id).WriteVarInt(orientation);
    }

    internal static void ShowEffect(Player player, BlockPos mirror, List<BlockPos> targets)
    {
        foreach (ServerPlayer watcher in PlayerLookup.Tracking(player))
            if (watcher != player)
                Send(watcher, mirror, targets);
        if (player is ServerPlayer { Connection: not null } builder)
            Send(builder, mirror, targets);
    }

    private static void Send(ServerPlayer player, BlockPos mirror, List<BlockPos> targets)
    {
        PacketByteBuf buffer = PacketByteBufs.Create().WriteBlockPos(mirror).WriteVarInt(targets.Count);
        foreach (BlockPos target in targets)
            buffer.WriteBlockPos(target);
        ServerPlayNetworking.Send(player, Effect, buffer);
    }
}
