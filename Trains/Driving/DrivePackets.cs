using Arc.Api.Networking;
using Arc.Api.Util;
using ConsolesForever.Core;
using ConsolesForever.Server.Players;

namespace ArcCreate.Trains.Driving;

internal static class DrivePackets
{
    internal const int Interval = 5;

    internal static Identifier Start { get; } = new(CreateMod.Id, "drive_start");
    internal static Identifier Stop { get; } = new(CreateMod.Id, "drive_stop");
    internal static Identifier Status { get; } = new(CreateMod.Id, "drive_status");
    internal static Identifier Press { get; } = new(CreateMod.Id, "drive_press");
    internal static Identifier Leave { get; } = new(CreateMod.Id, "drive_leave");
    internal static Identifier Throttle { get; } = new(CreateMod.Id, "drive_throttle");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Press, (server, player, handler, buffer, sender) =>
            TrainDrivers.Press(player, buffer.ReadUnsignedByte()));
        ServerPlayNetworking.RegisterGlobalReceiver(Leave, (server, player, handler, buffer, sender) =>
            TrainDrivers.Leave(player));
        ServerPlayNetworking.RegisterGlobalReceiver(Throttle, (server, player, handler, buffer, sender) =>
            TrainDrivers.SetThrottle(player, buffer.ReadFloat()));
    }

    internal static void SendStart(ServerPlayer player, int body, BlockPos controls)
    {
        ServerPlayNetworking.Send(player, Start,
            PacketByteBufs.Create().WriteVarInt(body).WriteBlockPos(controls));
    }

    internal static void SendStop(ServerPlayer player)
    {
        ServerPlayNetworking.Send(player, Stop, PacketByteBufs.Create());
    }

    internal static void SendStatus(ServerPlayer player, DriveStatus status)
    {
        PacketByteBuf buffer = PacketByteBufs.Create();
        status.Write(buffer);
        ServerPlayNetworking.Send(player, Status, buffer);
    }
}
