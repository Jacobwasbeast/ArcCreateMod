using Arc;
using Arc.Api.BlockEntities;
using Arc.Api.Event.Lifecycle;
using Arc.Api.Event.Player;
using Arc.Api.ItemGroups;
using Arc.Api.ObjectBuilder;
using Arc.Api.Particles;
using Arc.Api.Registries;
using Arc.Api.Transfer;
using Arc.Api.Util;
using ArcCreate.Advancements;
using ArcCreate.Belts;
using ArcCreate.Burners;
using ArcCreate.ChainConveyors;
using ArcCreate.Commands;
using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Crushing;
using ArcCreate.Decoration;
using ArcCreate.Decoration.Copper;
using ArcCreate.Decoration.Metalwork;
using ArcCreate.Deployers;
using ArcCreate.Equipment;
using ArcCreate.Fans;
using ArcCreate.Fans.Nozzles;
using ArcCreate.Fluids.Drains;
using ArcCreate.Fluids.Hoses;
using ArcCreate.Fluids.Liquids;
using ArcCreate.Fluids.Pipes;
using ArcCreate.Fluids.Spouts;
using ArcCreate.Fluids.Tanks;
using ArcCreate.Foods;
using ArcCreate.Generators;
using ArcCreate.Generators.Valves;
using ArcCreate.Generators.Wheels;
using ArcCreate.Kinetics;
using ArcCreate.Logistics;
using ArcCreate.Logistics.Chutes;
using ArcCreate.Logistics.Depots;
using ArcCreate.Logistics.Filters;
using ArcCreate.Logistics.Funnels;
using ArcCreate.Logistics.Hatches;
using ArcCreate.Logistics.Tunnels;
using ArcCreate.Logistics.Vaults;
using ArcCreate.Machines;
using ArcCreate.Materials;
using ArcCreate.Multiblocks;
using ArcCreate.Packages;
using ArcCreate.Packages.Ports;
using ArcCreate.Processing;
using ArcCreate.Rails;
using ArcCreate.Redstone;
using ArcCreate.Relays;
using ArcCreate.Relays.Encased;
using ArcCreate.Relays.Placing;
using ArcCreate.Sandpaper;
using ArcCreate.Schematics;
using ArcCreate.Sequencing;
using ArcCreate.Settings;
using ArcCreate.Settings.Server;
using ArcCreate.Soundscapes;
using ArcCreate.Steam;
using ArcCreate.Stock;
using ArcCreate.Trains.Bogeys;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Driving;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Observers;
using ArcCreate.Trains.Schedules;
using ArcCreate.Trains.Signals;
using ArcCreate.Trains.Sounds;
using ArcCreate.Trains.Stations;
using ArcCreate.Trains.Tracks;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Sounds;
using static ArcCreate.CreateRegistry;
using GameItems = ConsolesForever.Items.Items;

namespace ArcCreate;

public sealed class CreateMod : IModInitializer
{
    internal const string Id = "create";
    private const float BeltHardness = 0.8f;
    private const float CrankCapacity = 8.0f;
    private const float WaterWheelCapacity = 32.0f;
    private const float MotorCapacity = 16384.0f;
    private const float MillstoneImpact = 4.0f;
    private const float PressImpact = 8.0f;
    private const float MixerImpact = 4.0f;
    private const float FanImpact = 2.0f;
    private const float CrushingWheelImpact = 8.0f;
    private const float PumpImpact = 4.0f;
    private const float BurnerHardness = 3.0f;
    private const float BurnerResistance = 6.0f;
    private const float VaultHardness = 3.0f;
    private const float VaultResistance = 1200.0f;

    internal static BlockEntityType<RelayBlockEntity> RelayType { get; private set; }
    internal static BlockEntityType<GearboxBlockEntity> GearboxType { get; private set; }
    internal static BlockEntityType<HandCrankBlockEntity> HandCrankType { get; private set; }
    internal static BlockEntityType<CreativeMotorBlockEntity> CreativeMotorType { get; private set; }
    internal static BlockEntityType<WaterWheelBlockEntity> WaterWheelType { get; private set; }
    internal static BlockEntityType<MillstoneBlockEntity> MillstoneType { get; private set; }
    internal static BlockEntityType<PressBlockEntity> PressType { get; private set; }
    internal static BlockEntityType<MixerBlockEntity> MixerType { get; private set; }
    internal static BlockEntityType<BasinBlockEntity> BasinType { get; private set; }
    internal static BlockEntityType<FanBlockEntity> FanType { get; private set; }
    internal static BlockEntityType<BeltBlockEntity> BeltType { get; private set; }
    internal static BlockEntityType<BurnerBlockEntity> BurnerType { get; private set; }
    internal static BlockEntityType<TankBlockEntity> TankType { get; private set; }
    internal static BlockEntityType<TankBlockEntity> CreativeTankType { get; private set; }
    internal static PipeBlock Pipe { get; private set; }
    internal static BlockEntityType<PipeBlockEntity> PipeType { get; private set; }
    internal static BlockEntityType<PumpBlockEntity> PumpType { get; private set; }
    internal static BlockEntityType<ValveBlockEntity> ValveType { get; private set; }
    internal static BlockEntityType<SpoutBlockEntity> SpoutType { get; private set; }
    internal static BlockEntityType<ItemDrainBlockEntity> ItemDrainType { get; private set; }
    internal static BlockEntityType<DepotBlockEntity> DepotType { get; private set; }
    internal static BlockEntityType<ChuteBlockEntity> ChuteType { get; private set; }
    internal static BlockEntityType<FunnelBlockEntity> FunnelType { get; private set; }
    internal static BlockEntityType<VaultBlockEntity> VaultType { get; private set; }
    internal static BlockEntityType<TunnelBlockEntity> TunnelType { get; private set; }
    internal static BlockEntityType<BrassTunnelBlockEntity> BrassTunnelType { get; private set; }
    internal static BlockEntityType<CrushingWheelBlockEntity> CrushingWheelType { get; private set; }
    internal static BlockEntityType<CrusherBlockEntity> CrusherType { get; private set; }
    internal static CrusherBlock Crusher { get; private set; }
    internal static SoundEvent SpoutSound { get; private set; }
    internal static SoundEvent SandingSound { get; private set; }
    internal static ParticleType AirFlow { get; private set; }
    internal static ParticleType ChuteAir { get; private set; }
    internal static ParticleType SpinRing { get; private set; }
    internal static ParticleType FluidDrop { get; private set; }
    internal static ShaftBlock Shaft { get; private set; }
    internal static CogwheelBlock Cogwheel { get; private set; }
    internal static CogwheelBlock LargeCogwheel { get; private set; }
    internal static GearboxBlock Gearbox { get; private set; }
    internal static BeltBlock Belt { get; private set; }
    internal static BurnerBlock BurnerBlock { get; private set; }
    internal static LitBurnerBlock LitBurner { get; private set; }
    internal static Item Burner { get; private set; }
    internal static Item EmptyBurner { get; private set; }
    internal static Item CreativeCake { get; private set; }
    internal static Item VerticalGearbox { get; private set; }
    internal static Item BeltConnector { get; private set; }
    internal static Item Wrench { get; private set; }
    internal static Item Sandpaper { get; private set; }
    internal static Item RedSandpaper { get; private set; }

    public void OnInitialize()
    {
        CreateMaterials.Register();
        Shaft = AddBlock("shaft", SoundType.Stone, new ShaftBlock());
        AddItem("shaft", new GuidedItem(Shaft,
            (level, pos, hit) => ShaftPlacement.Find(level, pos, hit, Shaft)));
        Cogwheel = AddBlock("cogwheel", SoundType.Wood, new CogwheelBlock(CogSize.Small));
        AddItem("cogwheel", new GuidedItem(Cogwheel,
            (level, pos, hit) => CogwheelPlacement.Find(level, pos, hit, Cogwheel)));
        LargeCogwheel = AddBlock("large_cogwheel", SoundType.Wood, new CogwheelBlock(CogSize.Large));
        AddItem("large_cogwheel", new GuidedItem(LargeCogwheel,
            (level, pos, hit) => CogwheelPlacement.Find(level, pos, hit, LargeCogwheel)));
        Gearbox = AddBlock("gearbox", SoundType.Wood, new GearboxBlock());
        AddItem("gearbox", new KineticItem(Gearbox));
        VerticalGearbox = AddItem("vertical_gearbox", new VerticalGearboxItem(Gearbox));
        HandCrankBlock crank = AddBlock("hand_crank", SoundType.Wood,
            new HandCrankBlock { StressCapacity = CrankCapacity });
        AddItem("hand_crank", new KineticItem(crank));
        WaterWheelBlock wheel = AddBlock("water_wheel", SoundType.Wood,
            new WaterWheelBlock { StressCapacity = WaterWheelCapacity });
        Item wheelItem = AddItem("water_wheel", new KineticItem(wheel));
        CreativeMotorBlock motor = AddBlock("creative_motor", SoundType.Stone,
            new CreativeMotorBlock { StressCapacity = MotorCapacity });
        AddItem("creative_motor", new KineticItem(motor));
        MillstoneBlock millstone = AddBlock("millstone", SoundType.Stone,
            new MillstoneBlock { StressImpact = MillstoneImpact });
        AddItem("millstone", new KineticItem(millstone));
        CrushingWheelBlock crushingWheel = AddBlock("crushing_wheel", SoundType.Stone,
            new CrushingWheelBlock { StressImpact = CrushingWheelImpact });
        AddItem("crushing_wheel", new KineticItem(crushingWheel));
        Crusher = AddBlock("crushing_wheel_controller", SoundType.Stone, new CrusherBlock());
        PressBlock press = AddBlock("mechanical_press", SoundType.Stone, new PressBlock { StressImpact = PressImpact });
        AddItem("mechanical_press", new ProcessorItem(press));
        MixerBlock mixer = AddBlock("mechanical_mixer", SoundType.Stone, new MixerBlock { StressImpact = MixerImpact });
        AddItem("mechanical_mixer", new ProcessorItem(mixer));
        BasinBlock basin = AddBlock("basin", SoundType.Metal, new BasinBlock());
        AddItem("basin", new BlockItem(basin));
        FanBlock fan = AddBlock("encased_fan", SoundType.Stone, new FanBlock { StressImpact = FanImpact });
        AddItem("encased_fan", new KineticItem(fan));
        Belt = AddBlock("belt", SoundType.Cloth, new BeltBlock(), BeltHardness, BeltHardness);
        BeltConnector = AddItem("belt_connector", new BeltConnectorItem());
        BurnerBlock = AddBlock("blaze_burner", SoundType.Metal, new BurnerBlock(), BurnerHardness, BurnerResistance);
        Burner = AddItem("blaze_burner", new BurnerItem(BurnerBlock));
        EmptyBurner = AddItem("empty_blaze_burner", new EmptyBurnerItem(BurnerBlock));
        LitBurner = AddBlock("lit_blaze_burner", SoundType.Metal, new LitBurnerBlock(), BurnerHardness,
            BurnerResistance);
        CreativeCake = AddItem("creative_blaze_cake", new Item());
        TankBlock tank = AddBlock("fluid_tank", SoundType.Metal, new TankBlock(false));
        AddItem("fluid_tank", new MultiblockItem(tank));
        TankBlock creativeTank = AddBlock("creative_fluid_tank", SoundType.Metal, new TankBlock(true));
        AddItem("creative_fluid_tank", new MultiblockItem(creativeTank));
        Pipe = AddBlock("fluid_pipe", SoundType.Metal, new PipeBlock());
        AddItem("fluid_pipe", new BlockItem(Pipe));
        CreatePipes.Register();
        CreateHoses.Register();
        PumpBlock pump = AddBlock("mechanical_pump", SoundType.Metal, new PumpBlock { StressImpact = PumpImpact });
        AddItem("mechanical_pump", new KineticItem(pump));
        ValveBlock valve = AddBlock("fluid_valve", SoundType.Metal, new ValveBlock());
        AddItem("fluid_valve", new KineticItem(valve));
        SpoutBlock spout = AddBlock("spout", SoundType.Metal, new SpoutBlock());
        AddItem("spout", new SpoutItem(spout));
        ItemDrainBlock drain = AddBlock("item_drain", SoundType.Metal, new ItemDrainBlock());
        AddItem("item_drain", new BlockItem(drain));
        DepotBlock depot = AddBlock("depot", SoundType.Stone, new DepotBlock());
        AddItem("depot", new BlockItem(depot));
        ChuteBlock chute = AddBlock("chute", SoundType.NetheriteBlock, new ChuteBlock());
        AddItem("chute", new ChuteItem(chute));
        FunnelBlock andesiteFunnel = AddBlock("andesite_funnel", SoundType.Stone, new FunnelBlock());
        AddBlock("andesite_belt_funnel", SoundType.Stone, andesiteFunnel.BeltForm);
        AddItem("andesite_funnel", new FunnelItem(andesiteFunnel));
        FunnelBlock brassFunnel = AddBlock("brass_funnel", SoundType.Metal, new FunnelBlock(true));
        AddBlock("brass_belt_funnel", SoundType.Metal, brassFunnel.BeltForm);
        AddItem("brass_funnel", new FunnelItem(brassFunnel));
        TunnelBlock andesiteTunnel = AddBlock("andesite_tunnel", SoundType.Stone,
            new TunnelBlock(BeltCasing.Andesite));
        AddItem("andesite_tunnel", new BlockItem(andesiteTunnel));
        BrassTunnelBlock brassTunnel = AddBlock("brass_tunnel", SoundType.Metal, new BrassTunnelBlock());
        AddItem("brass_tunnel", new BlockItem(brassTunnel));
        VaultBlock vault = AddBlock("item_vault", new VaultBlock(), ArcBlockSettings.Of(Material.Metal)
            .Strength(VaultHardness, VaultResistance).Sounds(SoundType.NetheriteBlock));
        AddItem("item_vault", new MultiblockItem(vault));
        Wrench = AddItem("wrench", new WrenchItem());
        Sandpaper = AddItem("sand_paper", new SandpaperItem());
        RedSandpaper = AddItem("red_sand_paper", new SandpaperItem());
        RegisterMovements(crank, andesiteFunnel, brassFunnel, tank, creativeTank, vault);
        RegisterActors(basin, andesiteFunnel, brassFunnel);
        CreateNozzles.Register();
        CreateRotation.Register();
        CreateMachines.Register();
        CreateActors.Register();
        CreateTracks.Register();
        CreateRailway.Register();
        CreateSignals.Register();
        CreateBogeys.Register();
        CreateDriving.Register();
        CreateCarriages.Register();
        CreateStations.Register();
        CreateObservers.Register();
        CreateSchedules.Register();
        CreateSteam.Register();
        CreateFluids.Register();
        CreateFoods.Register();
        CreateLogistics.Register();
        CreateFilters.Register();
        CreateMetalwork.RegisterGirderShaft();
        CreateRotation.Relays.Add(CreateMetalwork.GirderShaft);
        RelayType = AddType("simple_kinetic", () => new RelayBlockEntity(), CreateRotation.Relays.ToArray());
        GearboxType = AddType("gearbox", () => new GearboxBlockEntity(), Gearbox);
        HandCrankType = AddType("hand_crank", () => new HandCrankBlockEntity(), crank);
        WaterWheelType = AddType("water_wheel", () => new WaterWheelBlockEntity(), wheel);
        CreativeMotorType = AddType("motor", () => new CreativeMotorBlockEntity(), motor);
        MillstoneType = AddType("millstone", () => new MillstoneBlockEntity(), millstone);
        CrushingWheelType = AddType("crushing_wheel", () => new CrushingWheelBlockEntity(), crushingWheel);
        CrusherType = AddType("crushing_wheel_controller", () => new CrusherBlockEntity(), Crusher);
        PressType = AddType("mechanical_press", () => new PressBlockEntity(), press);
        MixerType = AddType("mechanical_mixer", () => new MixerBlockEntity(), mixer);
        BasinType = AddType("basin", () => new BasinBlockEntity(), basin);
        FanType = AddType("encased_fan", () => new FanBlockEntity(), fan);
        BeltType = AddType("belt", () => new BeltBlockEntity(), Belt);
        BurnerType = AddType("blaze_heater", () => new BurnerBlockEntity(), BurnerBlock);
        TankType = AddType("fluid_tank", () => new TankBlockEntity(false), tank);
        CreativeTankType = AddType("creative_fluid_tank", () => new TankBlockEntity(true), creativeTank);
        PipeType = AddType("fluid_pipe", () => new PipeBlockEntity(), Pipe, CreatePipes.Encased);
        PumpType = AddType("mechanical_pump", () => new PumpBlockEntity(), pump);
        ValveType = AddType("fluid_valve", () => new ValveBlockEntity(), valve);
        SpoutType = AddType("spout", () => new SpoutBlockEntity(), spout);
        ItemDrainType = AddType("item_drain", () => new ItemDrainBlockEntity(), drain);
        DepotType = AddType("depot", () => new DepotBlockEntity(), depot);
        FunnelType = AddType("funnel", () => new FunnelBlockEntity(), andesiteFunnel, andesiteFunnel.BeltForm,
            brassFunnel, brassFunnel.BeltForm);
        TunnelType = AddType("andesite_tunnel", () => new TunnelBlockEntity(), andesiteTunnel);
        BrassTunnelType = AddType("brass_tunnel", () => new BrassTunnelBlockEntity(), brassTunnel);
        VaultType = AddType("item_vault", () => new VaultBlockEntity(), vault);
        ChuteType = AddType("chute", () => new ChuteBlockEntity(), chute);
        ItemStorage.Sided.RegisterForBlockEntity(VaultType, (entity, side) => entity.Controller?.Contents.Storage);
        FluidStorage.Sided.RegisterForBlockEntity(TankType, (entity, side) => entity.Controller?.Storage);
        FluidStorage.Sided.RegisterForBlockEntity(CreativeTankType, (entity, side) => entity.Controller?.Storage);
        FluidStorage.Sided.RegisterForBlockEntity(BasinType, (entity, side) => entity.Fluids);
        FluidStorage.Sided.RegisterForBlockEntity(SpoutType,
            (entity, side) => side == Direction.Down ? null : entity.Cell);
        FluidStorage.Sided.RegisterForBlockEntity(ItemDrainType,
            (entity, side) => side == Direction.UP ? null : entity.Storage);
        CreateRails.Register();
        CreateContraptions.Register();
        CreateMovedBlocks.Register();
        CreateMovedBlocks.RegisterStorage(vault, depot, tank, creativeTank);
        SpoutTargets.RegisterDefaults();
        SpoutSound = AddSound("spout");
        SandingSound = AddSound("sanding_short");
        MachineNoise.Register();
        AirFlow = Registry.Register(Registry.ParticleTypes, Id + ":air_flow", ArcParticleTypes.WithData(3));
        ChuteAir = Registry.Register(Registry.ParticleTypes, Id + ":air", ArcParticleTypes.WithData(2));
        SpinRing = Registry.Register(Registry.ParticleTypes, Id + ":rotation_indicator", ArcParticleTypes.WithData(5));
        FluidDrop = Registry.Register(Registry.ParticleTypes, Id + ":fluid_drop", ArcParticleTypes.WithData(1));
        CreateDecoration.Register();
        ArrivalChimes.RegisterDefaults();
        CreateRedstone.Register();
        CreateEquipment.Register();
        CreatePackages.Register();
        CreatePorts.Register();
        CreateStock.Register();
        CreateSchematics.Register();
        DroppedItemAir.Register();
        CrushedEntities.Register();
        ProcessingRecipes.Register();
        ArcItemGroupBuilder.Create(new Identifier(Id, "base")).Icon(() => new ItemInstance(wheelItem))
            .AppendItems(stacks =>
            {
                foreach (Item item in CreateRegistry.Items)
                    stacks.Add(new ItemInstance(item));
            }).Build();
        CreateAdvancements.Register();
        BlockNumbers.Register();
        SequenceChannel.Register();
        ChainPackets.Register();
        ChainRiders.Register();
        UseBlockCallback.Event.Register(BlockNumbers.Use);
        UseBlockCallback.Event.Register(BlockFilters.Use);
        UseBlockCallback.Event.Register(ItemHatchBlock.Deposit);
        UseBlockCallback.Event.Register(ValveHandleBlock.Use);
        UseBlockCallback.Event.Register(CasingApplication.Use);
        UseBlockCallback.Event.Register(Encasings.Use);
        UseBlockCallback.Event.Register(CopperCare.Use);
        UseBlockCallback.Event.Register(FunnelItem.Use);
        ServerBlockEntityEvents.BlockEntityUnload.Register((entity, world) =>
        {
            if (entity is KineticBlockEntity kinetic)
                kinetic.Unload();
            if (entity is IPipe holder)
                holder.Flow.Unload();
            if (entity is VaultBlockEntity part)
                part.Unload();
        });
        ServerWorldEvents.Unload.Register((server, world) =>
        {
            KineticNetworks.Forget(world);
            DeployerPlayer.Forget(world);
        });
        ServerLifecycleEvents.ServerStopped.Register(server =>
        {
            KineticNetworks.Clear();
            DeployerPlayer.Clear();
        });
        WorldRules.Register();
        ServerSettings.Register();
        CreateCommands.Register();
    }

    private static void RegisterActors(BasinBlock basin, FunnelBlock andesiteFunnel, FunnelBlock brassFunnel)
    {
        ActorBehaviour.Register(andesiteFunnel, new FunnelActor(andesiteFunnel));
        ActorBehaviour.Register(brassFunnel, new FunnelActor(brassFunnel));
        ActorBehaviour.Register(basin, new BasinActor());
        ActorBehaviour.Register(BurnerBlock, new BurnerActor());
    }

    private static void RegisterMovements(HandCrankBlock crank, FunnelBlock andesiteFunnel, FunnelBlock brassFunnel,
        params Block[] multiblocks)
    {
        BlockMovement.Register(crank, HandleBlock.Movement);
        BlockMovement.Register(Belt, new BeltMovement());
        BlockMovement.Register(andesiteFunnel.BeltForm, new BrittleMovement());
        BlockMovement.Register(brassFunnel.BeltForm, new BrittleMovement());
        foreach (Block block in multiblocks)
            BlockMovement.Register(block, new MultiblockMovement());
    }
}
