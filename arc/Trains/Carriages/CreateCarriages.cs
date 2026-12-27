using Arc.Api.Entity;
using Arc.Api.Networking;
using ArcCreate.Contraptions;

namespace ArcCreate.Trains.Carriages;

internal static class CreateCarriages
{
    internal static EntityType<CarriageEntity> EntityType { get; private set; }

    internal static void Register()
    {
        ContraptionTypes.Register(CarriageContraption.Id, () => new CarriageContraption());
        EntityType = CreateContraptions.AddMover("carriage_contraption", level => new CarriageEntity(level));
        TrainImpact.Register();
        ServerPlayConnectionEvents.Disconnect.Register((handler, server) =>
        {
            if (handler.Player.GetVehicle() is CarriageEntity)
                handler.Player.StopRiding();
        });
    }
}
