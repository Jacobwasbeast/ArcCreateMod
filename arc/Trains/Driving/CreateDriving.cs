using Arc.Api.Event.Lifecycle;
using Arc.Api.Networking;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Interactions;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Trains.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcCreate.Trains.Driving;

internal static class CreateDriving
{
    private const float Hardness = 3.0f;
    private const float Resistance = 6.0f;

    internal static TrainControlsBlock Controls { get; private set; }

    internal static void Register()
    {
        Controls = CreateRegistry.AddBlock("controls", new TrainControlsBlock(),
            ArcBlockSettings.Of(Material.Metal, MaterialColor.TerracottaBrown).Strength(Hardness, Resistance)
                .Sounds(SoundType.Metal).BreakByTool(ArcToolTags.Pickaxes).NonOpaque());
        CreateRegistry.AddItem("controls", new BlockItem(Controls));
        BlockMovement.Register(Controls, new TrainControlsMovement());
        MovedInteraction.Register(Controls, new TrainControlsInteraction());
        ActorBehaviour.Register(Controls, new TrainControlsActor());
        DrivePackets.Register();
        TrainSounds.Register();
        ServerTickEvents.StartServerTick.Register(server => TrainDrivers.Tick());
        ServerLifecycleEvents.ServerStopped.Register(server => TrainDrivers.Clear());
        ServerPlayConnectionEvents.Disconnect.Register((handler, server) => TrainDrivers.Leave(handler.Player));
    }
}
