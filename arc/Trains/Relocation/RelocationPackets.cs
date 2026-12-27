using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Notices;
using ArcCreate.Settings;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Targets;
using ConsolesForever.Server.Players;

namespace ArcCreate.Trains.Relocation;

internal static class RelocationPackets
{
    internal const double Range = 24.0;
    private const double ServerRange = 64.0;

    internal static Identifier Move { get; } = new(CreateMod.Id, "relocate_train");
    internal static Identifier Moved { get; } = new(CreateMod.Id, "relocated_carriage");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Move, (server, player, handler, buffer, sender) =>
            Receive(player, buffer.ReadVarInt(), TargetPackets.Read(buffer)));
    }

    internal static PacketByteBuf Write(CarriageEntity body, TrackPick pick)
    {
        return PacketByteBufs.Create().WriteVarInt(body.Id).WriteBytes(TargetPackets.Write(pick).GetWrittenBytes());
    }

    private static void Receive(ServerPlayer player, int id, TrackPick pick)
    {
        if (!SettingRights.MayChange(player) || !player.IsAlive() || player.IsPassenger() ||
            pick.Pos.DistSqr(player.X, player.Y, player.Z) > ServerRange * ServerRange ||
            !player.Level.HasChunkAt(pick.Pos) ||
            player.Level.GetEntity(id) is not CarriageEntity { Removed: false, Carriage.Train: { } train } body ||
            player.DistanceToSqr(body) > ServerRange * ServerRange)
            return;
        if (train.Engine.Speed != 0.0)
        {
            PlayerNotice.Tell(player, RelocationKeys.Moving);
            return;
        }

        if (TrainSpot.Find(train, player.Level, pick) is not { IsFree: true } spot)
        {
            PlayerNotice.Tell(player, RelocationKeys.Invalid);
            return;
        }

        spot.Take(train);
        PlayerNotice.Tell(player, RelocationKeys.Success);
        foreach (Carriage carriage in train.Carriages)
            foreach (CarriagePresence presence in carriage.Presences)
                if (presence.Body is { } moved)
                    Announce(moved);
    }

    private static void Announce(CarriageEntity body)
    {
        body.SpareNearby();
        foreach (ServerPlayer player in PlayerLookup.Tracking(body))
            ServerPlayNetworking.Send(player, Moved, PacketByteBufs.Create().WriteVarInt(body.Id));
    }
}
