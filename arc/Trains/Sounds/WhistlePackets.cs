using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Trains.Driving;
using ArcCreate.Trains.Running;
using ConsolesForever.Server;
using ConsolesForever.Server.Players;

namespace ArcCreate.Trains.Sounds;

internal static class WhistlePackets
{
    internal const int Interval = 5;

    internal static Identifier Channel { get; } = new(CreateMod.Id, "train_whistle");

    internal static Identifier Request { get; } = new(CreateMod.Id, "train_whistle_request");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Request, (server, player, handler, buffer, sender) =>
            TrainDrivers.Whistle(player, buffer.ReadBoolean()));
    }

    internal static void Send(Train train, bool isHeld)
    {
        foreach (ServerPlayer player in PlayerLookup.All(MinecraftServer.Instance))
            ServerPlayNetworking.Send(player, Channel,
                PacketByteBufs.Create().WriteLong(train.Id).WriteBoolean(isHeld));
    }
}
