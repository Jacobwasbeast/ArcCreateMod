using Arc.Api.Client.Networking;
using ArcCreate.Trains.Carriages;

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
    }
}
