using System.Collections.Generic;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Decoration.Seats;
using ConsolesForever.Entities;
using ConsolesForever.Server;
using ConsolesForever.Server.Players;

namespace ArcCreate.Contraptions.Networking;

/// <summary>
/// Tells a second player on the same console who rides an entity. Every player there gets its spawn packet, which
/// replaces the shared entity, but the game sends its own rider packets to one of them only.
/// </summary>
internal static class RiderPackets
{
    private const int NoRider = -1;

    internal static Identifier Channel { get; } = new(CreateMod.Id, "riders");

    internal static void Register() => EntityTrackingEvents.StartTracking.Register(Send);

    internal static void SendRidersOf(Entity vehicle)
    {
        foreach (ServerPlayer player in PlayerLookup.Tracking(vehicle))
            if (IsSecond(player))
                SendRidersOf(vehicle, player);
    }

    private static bool IsSecond(ServerPlayer player) =>
        !MinecraftServer.Instance.Players.CanReceiveAllPackets(player);

    private static void Send(Entity entity, ServerPlayer player)
    {
        if (entity is not (SeatEntity or ContraptionEntity) || !IsSecond(player))
            return;
        SendRidersOf(entity, player);
        if (entity.GetVehicle() is { } vehicle)
            SendRidersOf(vehicle, player);
    }

    private static void SendRidersOf(Entity vehicle, ServerPlayer player)
    {
        List<System.WeakReference<Entity>> riders = vehicle.GetPassengers();
        if (riders.Count == 0)
            return;
        PacketByteBuf buf = PacketByteBufs.Create();
        buf.WriteVarInt(vehicle.Id);
        buf.WriteVarInt(riders.Count);
        foreach (System.WeakReference<Entity> rider in riders)
            buf.WriteVarInt(rider.LockRef()?.Id ?? NoRider);
        ServerPlayNetworking.Send(player, Channel, buf);
    }
}
