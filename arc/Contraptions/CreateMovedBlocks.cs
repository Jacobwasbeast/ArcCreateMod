using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Dispensing;
using ArcCreate.Contraptions.GameActors;
using ArcCreate.Contraptions.Interactions;
using ArcCreate.Contraptions.Storage;
using ArcCreate.Fluids.Tanks;
using ArcCreate.Logistics.Depots;
using ArcCreate.Logistics.Vaults;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Network.Packets.Clientbound.Containers;
using ConsolesForever.Sounds;

namespace ArcCreate.Contraptions;

internal static class CreateMovedBlocks
{
    private const int ChestSlots = 27;
    private const int DispenserSlots = 9;

    internal static void Register()
    {
        InteractionPackets.Register();
        RegisterContainers();
        GameInteractions.Register();
        RegisterGameActors();
    }

    private static void RegisterGameActors()
    {
        MovedDispenses.Register();
        ActorBehaviour.Register(Blocks.Bell, new BellActor());
        ActorBehaviour.Register(Blocks.Dropper, new DropperActor());
        ActorBehaviour.Register(Blocks.Dispenser, new DispenserActor());
        var campfires = new CampfireActor();
        ActorBehaviour.Register(Blocks.Campfire, campfires);
        ActorBehaviour.Register(Blocks.SoulCampfire, campfires);
    }

    internal static void RegisterStorage(VaultBlock vault, DepotBlock depot, TankBlock tank, TankBlock creativeTank)
    {
        ItemMount.Register(vault, new ItemMount(VaultBlock.Slots) { HoldsFuel = false });
        ItemMount.Register(depot, new DepotMount());
        MovedInteraction.Register(depot, new DepotInteraction());
        var tanks = new TankActor();
        ActorBehaviour.Register(tank, tanks);
        ActorBehaviour.Register(creativeTank, tanks);
    }

    private static void RegisterContainers()
    {
        var chests = new ContainerInteraction
        {
            OpenSound = SoundEvents.ChestOpen, CloseSound = SoundEvents.ChestClose,
            FindOtherHalf = ChestBlock.GetConnectedDirection
        };
        AddContainer(Blocks.Chest, ChestSlots, chests);
        AddContainer(Blocks.TrappedChest, ChestSlots, chests);
        var barrels = new ContainerInteraction { OpenSound = SoundEvents.BarrelOpen };
        foreach (Block block in new[]
                 {
                     Blocks.Barrel, Blocks.ShulkerBox, Blocks.WhiteShulkerBox, Blocks.OrangeShulkerBox,
                     Blocks.MagentaShulkerBox, Blocks.LightBlueShulkerBox, Blocks.YellowShulkerBox,
                     Blocks.LimeShulkerBox, Blocks.PinkShulkerBox, Blocks.GrayShulkerBox, Blocks.LightGrayShulkerBox,
                     Blocks.CyanShulkerBox, Blocks.PurpleShulkerBox, Blocks.BlueShulkerBox, Blocks.BrownShulkerBox,
                     Blocks.GreenShulkerBox, Blocks.RedShulkerBox, Blocks.BlackShulkerBox
                 })
            AddContainer(block, ChestSlots, barrels);
        var dispensers = new ContainerInteraction { MenuType = ClientboundContainerOpenPacket.Trap };
        foreach (Block block in new[] { Blocks.Dispenser, Blocks.Dropper })
        {
            ItemMount.Register(block, new ItemMount(DispenserSlots) { IsShared = false });
            MovedInteraction.Register(block, dispensers);
        }
    }

    private static void AddContainer(Block block, int slots, ContainerInteraction interaction)
    {
        ItemMount.Register(block, new ItemMount(slots));
        MovedInteraction.Register(block, interaction);
    }
}
