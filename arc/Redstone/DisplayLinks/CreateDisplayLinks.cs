using Arc.Api.BlockEntities;
using Arc.Api.Event.Player;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Belts;
using ArcCreate.Contraptions.Elevators;
using ArcCreate.Decoration.Clocks;
using ArcCreate.Decoration.Displays;
using ArcCreate.Decoration.Seats;
using ArcCreate.Logistics.Tunnels;
using ArcCreate.Redstone.Detectors;
using ArcCreate.Redstone.DisplayLinks.Sources;
using ArcCreate.Redstone.DisplayLinks.Targets;
using ArcCreate.Relays;
using ArcCreate.Trains.Observers;
using ArcCreate.Trains.Stations;
using ConsolesForever.Blocks;
using GameEntityType = ConsolesForever.Entities.BlockEntityType;

namespace ArcCreate.Redstone.DisplayLinks;

internal static class CreateDisplayLinks
{
    private const float Hardness = 3.0f;
    private const float Resistance = 6.0f;

    internal static BlockEntityType<DisplayLinkBlockEntity> LinkType { get; private set; }

    internal static void Register()
    {
        DisplayLinkBlock link = CreateRegistry.AddBlock("display_link", new DisplayLinkBlock(),
            ArcBlockSettings.Of(Material.Metal, MaterialColor.TerracottaBrown).Strength(Hardness, Resistance)
                .Sounds(SoundType.Metal).BreakByTool(ArcToolTags.Pickaxes).BreakByTool(ArcToolTags.Axes).NonOpaque());
        CreateRegistry.AddItem("display_link", new DisplayLinkItem(link));
        LinkType = CreateRegistry.AddType("display_link", () => new DisplayLinkBlockEntity(), link);
        DisplayReservations.Register();
        DeathTally.Register();
        DisplayLinkChannel.Register();
        UseBlockCallback.Event.Register(DisplayLinkItem.Use);
        BeltTunnels.Passed += CountItems;
        RegisterTargets();
        RegisterMachines();
        RegisterBlocks();
    }

    private static void RegisterTargets()
    {
        DisplayTargets.Add(GameEntityType.Sign, new SignTarget());
        DisplayTargets.Add(GameEntityType.Lectern, new LecternTarget());
        DisplayTargets.Add(CreateDisplays.DisplayBoardType.GetGameType(), new BoardTarget());
        DisplayTargets.Add(CreateDisplays.NixieTubeType.GetGameType(), new NixieTarget());
    }

    private static void RegisterMachines()
    {
        Add(CreateRotation.SpeedometerType, new SpeedSource());
        Add(CreateRotation.StressometerType, new StressSource());
        Add(CreateClocks.ClockType, new TimeSource());
        Add(CreateClocks.ClockType, new StopwatchSource());
        Add(CreateDisplays.NixieTubeType, new NixieTubeSource());
        Add(CreateElevators.ContactType, new ElevatorFloorSource());
        Add(CreateDetectors.ObserverType, new ItemCountSource());
        Add(CreateDetectors.ObserverType, new ItemListSource());
        Add(CreateDetectors.ObserverType, new PackageAddressSource());
        Add(CreateDetectors.ObserverType, new FluidAmountSource());
        Add(CreateDetectors.ObserverType, new FluidListSource());
        Add(CreateDetectors.ThresholdType, new FillLevelSource());
        Add(CreateStations.StationType, new DeparturesSource());
        Add(CreateStations.StationType, new TrainStatusSource());
        Add(CreateObservers.ObserverType, new TrainNameSource());
        var boiler = new BoilerSource();
        Add(CreateMod.TankType, boiler);
        Add(CreateMod.CreativeTankType, boiler);
        var names = new ItemNamesSource();
        Add(CreateMod.BeltType, names);
        Add(CreateMod.DepotType, names);
        var collected = new CollectedItemsSource();
        var throughput = new ThroughputSource();
        Add(CreateMod.TunnelType, collected);
        Add(CreateMod.TunnelType, throughput);
        Add(CreateMod.BrassTunnelType, collected);
        Add(CreateMod.BrassTunnelType, throughput);
    }

    private static void RegisterBlocks()
    {
        DisplaySources.Add(GameEntityType.EnchantmentTableEntity, new EnchantingSource());
        DisplaySources.Add(Blocks.Target, new RedstonePowerSource());
        DisplaySources.Add(Blocks.RespawnAnchor, new DeathsSource());
        var sitting = new EntityNameSource();
        foreach (SeatBlock seat in CreateSeats.Seats)
            DisplaySources.Add(seat, sitting);
    }

    private static void Add(BlockEntityTypeBase type, DisplaySource source)
    {
        DisplaySources.Add(type.GetGameType(), source);
    }

    private static void CountItems(TunnelBlockEntity tunnel, int count)
    {
        DisplayLinkBlock.Visit(tunnel.Level, tunnel.Pos, link => link.CountItems(count));
    }
}
