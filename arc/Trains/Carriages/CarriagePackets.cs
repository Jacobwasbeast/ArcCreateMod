using Arc.Api.Networking;
using Arc.Api.Util;
using ConsolesForever.Server.Players;

namespace ArcCreate.Trains.Carriages;

internal static class CarriagePackets
{
    internal const int Interval = 3;

    internal static Identifier Report { get; } = new(CreateMod.Id, "carriage_report");

    internal static void Send(CarriageEntity body, CarriageReport report)
    {
        PacketByteBuf buffer = PacketByteBufs.Create();
        buffer.WriteVarInt(body.Id);
        report.Write(buffer);
        foreach (ServerPlayer player in PlayerLookup.Tracking(body))
            ServerPlayNetworking.Send(player, Report, buffer.Copy());
    }
}
