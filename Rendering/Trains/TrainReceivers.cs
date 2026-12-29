using System;
using Arc.Api.Client.Networking;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Trains.Aiming;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Driving;
using ArcCreate.Trains.Relocation;
using ArcCreate.Trains.Running;
using ConsolesForever.Client;
using ConsolesForever.Client.Network;
using ConsolesForever.Client.Players;

namespace ArcCreate.Rendering.Trains;

internal static class TrainReceivers
{
    internal static void Register()
    {
        ClientPlayNetworking.RegisterGlobalReceiver(CarriagePackets.Report, (client, handler, buffer, sender) =>
        {
            int id = buffer.ReadVarInt();
            if (handler.GetEntity(id) is CarriageEntity body)
                body.Show(CarriageReport.Read(buffer));
        });
        ClientPlayNetworking.RegisterGlobalReceiver(RelocationPackets.Moved, (client, handler, buffer, sender) =>
            (handler.GetEntity(buffer.ReadVarInt()) as CarriageEntity)?.SpareNearby());
        TrainImpact.Report = (player, body, damage) =>
            ClientPlayNetworking.Send(((LocalPlayer)player).PacketListener, TrainImpact.Struck,
                PacketByteBufs.Create().WriteVarInt(body.Id).WriteVarInt(damage));
        DriveSession.Register();
        Listen(DrivePackets.Start,
            (session, buffer) => session.Start(buffer.ReadVarInt(), buffer.ReadBlockPos()));
        Listen(DrivePackets.Stop, (session, buffer) => session.Stop());
        Listen(DrivePackets.Status, (session, buffer) => session.Receive(DriveStatus.Read(buffer)));
        ClientPlayNetworking.RegisterGlobalReceiver(TrainMessages.Channel, (client, handler, buffer, sender) =>
        {
            if (FindPlayer(client, handler) is { UserIndex: >= 0 } player)
                TrainNotices.Show(player, buffer);
        });
        ClientPlayConnectionEvents.Disconnect.Register((handler, client) => Forget(client, handler));
    }

    private static void Listen(Identifier channel, Action<DriveSession, PacketByteBuf> handle)
    {
        ClientPlayNetworking.RegisterGlobalReceiver(channel, (client, handler, buffer, sender) =>
        {
            if (FindPlayer(client, handler) is { UserIndex: >= 0 } player)
                handle(DriveSession.Of(player), buffer);
        });
    }

    private static void Forget(Minecraft client, ClientPacketListener handler)
    {
        for (int pad = 0; pad < client.LocalPlayers.Length; pad++)
        {
            if (client.LocalPlayers[pad] is { } player && player.PacketListener != handler)
                continue;
            DriveSession.Of(pad).Stop();
            TrackAim.Forget(pad);
            CurveBreaking.Forget(pad);
        }
    }

    private static LocalPlayer FindPlayer(Minecraft client, ClientPacketListener handler)
    {
        foreach (MultiplayerLocalPlayer player in client.LocalPlayers)
            if (player != null && player.PacketListener == handler)
                return player;
        return null;
    }
}
