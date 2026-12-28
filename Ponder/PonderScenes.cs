using System;
using ArcCreate.Ponder.Scenes;
using ArcCreate.Ponder.Scenes.Fluids;
using ArcCreate.Ponder.Scenes.Logistics;
using ArcCreate.Ponder.Scenes.Trains;
using ConsolesForever.Items;

namespace ArcCreate.Ponder;

internal static class PonderScenes
{
    internal static void Register()
    {
        RegisterKinetics();
        RegisterProcessing();
        RegisterLogistics();
        RegisterContraptions();
        RegisterMovers();
        RegisterActors();
        RegisterFluids();
        RegisterRedstone();
        RegisterPackages();
        RegisterTrains();
        RegisterDisplays();
        RegisterSteam();
    }

    private static void RegisterKinetics()
    {
        PonderBook.For("shaft").Add("shaft/relay", KineticsScenes.ShaftAsRelay);
        PonderBook.For("shaft", "andesite_encased_shaft", "brass_encased_shaft")
            .Add("shaft/encasing", KineticsScenes.ShaftsCanBeEncased);
        PonderBook.For("cogwheel")
            .Add("cog/small", KineticsScenes.CogAsRelay)
            .Add("cog/speedup", KineticsScenes.CogsSpeedUp)
            .Add("cog/encasing", KineticsScenes.CogwheelsCanBeEncased);
        PonderBook.For("large_cogwheel")
            .Add("cog/speedup", KineticsScenes.CogsSpeedUp)
            .Add("cog/large", KineticsScenes.LargeCogAsRelay)
            .Add("cog/encasing", KineticsScenes.CogwheelsCanBeEncased);
        PonderBook.For("belt_connector")
            .Add("belt/connect", BeltScenes.BeltConnector)
            .Add("belt/directions", BeltScenes.Directions)
            .Add("belt/transport", BeltScenes.Transport)
            .Add("belt/encasing", BeltScenes.BeltsCanBeEncased);
        PonderBook.For("andesite_casing", "brass_casing")
            .Add("shaft/encasing", KineticsScenes.ShaftsCanBeEncased)
            .Add("belt/encasing", BeltScenes.BeltsCanBeEncased);
        PonderBook.For("gearbox", "vertical_gearbox").Add("gearbox", KineticsScenes.Gearbox);
        PonderBook.For("clutch").Add("clutch", KineticsScenes.Clutch);
        PonderBook.For("gearshift").Add("gearshift", KineticsScenes.Gearshift);
        PonderBook.For("sequenced_gearshift").Add("sequenced_gearshift", KineticsScenes.SequencedGearshift);
        PonderBook.For("encased_fan")
            .Add("fan/direction", FanScenes.Airflow)
            .Add("fan/processing", FanScenes.Processing);
        PonderBook.For("creative_motor")
            .Add("creative_motor", KineticsScenes.CreativeMotor)
            .Add("creative_motor_mojang", KineticsScenes.CreativeMotorMojang);
        PonderBook.For("water_wheel").Add("water_wheel", KineticsScenes.WaterWheel);
        PonderBook.For("large_water_wheel").Add("large_water_wheel", KineticsScenes.LargeWaterWheel);
        PonderBook.For("hand_crank").Add("hand_crank", KineticsScenes.HandCrank);
        PonderBook.For("copper_valve_handle").Add("valve_handle", KineticsScenes.ValveHandle);
        PonderBook.For(Dyed("valve_handle")).Add("valve_handle", KineticsScenes.ValveHandle);
        PonderBook.For("encased_chain_drive").Add("chain_drive/relay", ChainDriveScenes.ChainDriveAsRelay);
        PonderBook.For("encased_chain_drive", "adjustable_chain_gearshift")
            .Add("chain_drive/gearshift", ChainDriveScenes.AdjustableChainGearshift);
        PonderBook.For("rotation_speed_controller").Add("speed_controller", KineticsScenes.SpeedController);
        PonderBook.For("speedometer").Add("gauges", KineticsScenes.Speedometer);
        PonderBook.For("stressometer").Add("gauges", KineticsScenes.Stressometer);
    }

    private static void RegisterProcessing()
    {
        PonderBook.For("millstone").Add("millstone", ProcessingScenes.Millstone);
        PonderBook.For("crushing_wheel").Add("crushing_wheel", ProcessingScenes.CrushingWheels);
        PonderBook.For("mechanical_mixer").Add("mechanical_mixer/mixing", ProcessingScenes.Mixing);
        PonderBook.For("mechanical_press")
            .Add("mechanical_press/pressing", ProcessingScenes.Pressing)
            .Add("mechanical_press/compacting", ProcessingScenes.Compacting);
        PonderBook.For("basin")
            .Add("basin", ProcessingScenes.Basin)
            .Add("mechanical_mixer/mixing", ProcessingScenes.Mixing)
            .Add("mechanical_press/compacting", ProcessingScenes.Compacting);
        PonderBook.For("empty_blaze_burner").Add("empty_blaze_burner", ProcessingScenes.EmptyBlazeBurner);
        PonderBook.For("blaze_burner").Add("blaze_burner", ProcessingScenes.BlazeBurner);
        PonderBook.For("depot").Add("depot", BeltScenes.Depot);
        PonderBook.For("weighted_ejector")
            .Add("weighted_ejector/eject", EjectorScenes.Ejector)
            .Add("weighted_ejector/split", EjectorScenes.SplitY)
            .Add("weighted_ejector/redstone", EjectorScenes.Redstone);
        PonderBook.For("mechanical_crafter")
            .Add("mechanical_crafter/setup", CrafterScenes.Setup)
            .Add("mechanical_crafter/connect", CrafterScenes.Connect);
        PonderBook.For("mechanical_crafter", "crafter_slot_cover")
            .Add("mechanical_crafter/covers", CrafterScenes.Covers);
    }

    private static void RegisterLogistics()
    {
        PonderBook.For("item_vault")
            .Add("item_vault/storage", ItemVaultScenes.Storage)
            .Add("item_vault/sizes", ItemVaultScenes.Sizes);
        PonderBook.For("chute")
            .Add("chute/downward", ChuteScenes.Downward)
            .Add("chute/upward", ChuteScenes.Upward);
        PonderBook.For("chute", "smart_chute").Add("chute/smart", ChuteScenes.Smart);
        PonderBook.For("brass_funnel").Add("funnels/brass", FunnelScenes.Brass);
        PonderBook.For("andesite_funnel", "brass_funnel")
            .Add("funnels/intro", FunnelScenes.Intro)
            .Add("funnels/direction", FunnelScenes.Directionality)
            .Add("funnels/compat", FunnelScenes.Compat)
            .Add("funnels/redstone", FunnelScenes.Redstone)
            .Add("funnels/transposer", FunnelScenes.Transposer);
        PonderBook.For("andesite_funnel").Add("funnels/brass", FunnelScenes.Brass);
        PonderBook.For("andesite_tunnel").Add("tunnels/andesite", TunnelScenes.Andesite);
        PonderBook.For("brass_tunnel")
            .Add("tunnels/brass", TunnelScenes.Brass)
            .Add("tunnels/brass_modes", TunnelScenes.BrassModes);
        PonderBook.For("mechanical_arm")
            .Add("mechanical_arm/setup", ArmScenes.Setup)
            .Add("mechanical_arm/filter", ArmScenes.Filtering)
            .Add("mechanical_arm/modes", ArmScenes.Modes)
            .Add("mechanical_arm/redstone", ArmScenes.Redstone);
    }

    private static void RegisterContraptions()
    {
        PonderBook.For("linear_chassis", "secondary_linear_chassis")
            .Add("chassis/linear_group", ChassisScenes.LinearGroup)
            .Add("chassis/linear_attachment", ChassisScenes.LinearAttachement);
        PonderBook.For("radial_chassis").Add("chassis/radial", ChassisScenes.Radial);
        PonderBook.For("super_glue").Add("super_glue", ChassisScenes.SuperGlue);
        PonderBook.For("sticker").Add("sticker", RedstoneScenes.Sticker);
    }

    private static void RegisterMovers()
    {
        PonderBook.For("mechanical_piston", "sticky_mechanical_piston")
            .Add("mechanical_piston/anchor", PistonScenes.Movement);
        PonderBook.For("mechanical_piston", "sticky_mechanical_piston", "piston_extension_pole")
            .Add("mechanical_piston/piston_pole", PistonScenes.Poles);
        PonderBook.For("mechanical_piston", "sticky_mechanical_piston")
            .Add("mechanical_piston/modes", PistonScenes.MovementModes);
        PonderBook.For("rope_pulley")
            .Add("rope_pulley/anchor", PulleyScenes.Movement)
            .Add("rope_pulley/modes", PulleyScenes.MovementModes)
            .Add("rope_pulley/multi_rope", PulleyScenes.MultiRope)
            .Add("rope_pulley/attachment", PulleyScenes.Attachment);
        PonderBook.For("elevator_pulley")
            .Add("elevator_pulley/elevator", ElevatorScenes.Elevator)
            .Add("elevator_pulley/multi_rope", ElevatorScenes.MultiRope);
        PonderBook.For("windmill_bearing")
            .Add("windmill_bearing/source", BearingScenes.WindmillsAsSource)
            .Add("windmill_bearing/structure", BearingScenes.WindmillsAnyStructure);
        PonderBook.For("white_sail").Add("sail", BearingScenes.Sail);
        PonderBook.For("sail_frame").Add("sail", BearingScenes.SailFrame);
        PonderBook.For("mechanical_bearing")
            .Add("mechanical_bearing/anchor", BearingScenes.MechanicalBearing)
            .Add("mechanical_bearing/modes", BearingScenes.BearingModes)
            .Add("mechanical_bearing/stabilized", BearingScenes.StabilizedBearings);
        PonderBook.For("clockwork_bearing").Add("clockwork_bearing", BearingScenes.Clockwork);
        PonderBook.For("gantry_shaft").Add("gantry/intro", GantryScenes.IntroForShaft);
        PonderBook.For("gantry_carriage").Add("gantry/intro", GantryScenes.IntroForPinion);
        PonderBook.For("gantry_shaft", "gantry_carriage")
            .Add("gantry/redstone", GantryScenes.Redstone)
            .Add("gantry/direction", GantryScenes.Travel)
            .Add("gantry/subgantry", GantryScenes.Subgantry);
        PonderBook.For("cart_assembler")
            .Add("cart_assembler/anchor", CartAssemblerScenes.Anchor)
            .Add("cart_assembler/modes", CartAssemblerScenes.Modes)
            .Add("cart_assembler/dual", CartAssemblerScenes.Dual)
            .Add("cart_assembler/rails", CartAssemblerScenes.Rails);
    }

    private static void RegisterActors()
    {
        PonderBook.For("portable_storage_interface")
            .Add("portable_interface/transfer", MovementActorScenes.PsiTransfer)
            .Add("portable_interface/redstone", MovementActorScenes.PsiRedstone);
        PonderBook.For("redstone_contact").Add("redstone_contact", RedstoneScenes.Contact);
        PonderBook.For("mechanical_saw")
            .Add("mechanical_saw/processing", MechanicalSawScenes.Processing)
            .Add("mechanical_saw/breaker", MechanicalSawScenes.TreeCutting)
            .Add("mechanical_saw/contraption", MechanicalSawScenes.Contraption);
        PonderBook.For("mechanical_drill")
            .Add("mechanical_drill/breaker", MechanicalDrillScenes.Breaker)
            .Add("mechanical_drill/contraption", MechanicalDrillScenes.Contraption);
        PonderBook.For("deployer")
            .Add("deployer/filter", DeployerScenes.Filter)
            .Add("deployer/modes", DeployerScenes.Modes)
            .Add("deployer/processing", DeployerScenes.Processing)
            .Add("deployer/redstone", DeployerScenes.Redstone)
            .Add("deployer/contraption", DeployerScenes.Contraption);
        PonderBook.For("mechanical_harvester").Add("harvester", MovementActorScenes.Harvester);
        PonderBook.For("mechanical_plough").Add("plough", MovementActorScenes.Plough);
        PonderBook.For("contraption_controls").Add("contraption_controls", MovementActorScenes.ContraptionControls);
        PonderBook.For("mechanical_roller")
            .Add("mechanical_roller/clear_and_pave", RollerScenes.ClearAndPave)
            .Add("mechanical_roller/fill", RollerScenes.Fill);
    }

    private static void RegisterFluids()
    {
        PonderBook.For("fluid_pipe")
            .Add("fluid_pipe/flow", PipeScenes.Flow)
            .Add("fluid_pipe/interaction", PipeScenes.Interaction)
            .Add("fluid_pipe/encasing", PipeScenes.Encasing);
        PonderBook.For("copper_casing").Add("fluid_pipe/encasing", PipeScenes.Encasing);
        PonderBook.For("mechanical_pump")
            .Add("mechanical_pump/flow", PumpScenes.Flow)
            .Add("mechanical_pump/speed", PumpScenes.Speed);
        PonderBook.For("fluid_valve").Add("fluid_valve", PipeScenes.Valve);
        PonderBook.For("smart_fluid_pipe").Add("smart_pipe", PipeScenes.Smart);
        PonderBook.For("fluid_tank")
            .Add("fluid_tank/storage", FluidTankScenes.Storage)
            .Add("fluid_tank/sizes", FluidTankScenes.Sizes);
        PonderBook.For("creative_fluid_tank")
            .Add("fluid_tank/storage_creative", FluidTankScenes.Creative)
            .Add("fluid_tank/sizes_creative", FluidTankScenes.Sizes);
        PonderBook.For("hose_pulley")
            .Add("hose_pulley/intro", HosePulleyScenes.Intro)
            .Add("hose_pulley/level", HosePulleyScenes.Level)
            .Add("hose_pulley/infinite", HosePulleyScenes.Infinite);
        PonderBook.For("spout").Add("spout", SpoutScenes.Filling);
        PonderBook.For("item_drain").Add("item_drain", DrainScenes.Emptying);
        PonderBook.For("portable_fluid_interface")
            .Add("portable_interface/transfer_fluid", FluidMovementActorScenes.Transfer)
            .Add("portable_interface/redstone_fluid", MovementActorScenes.PsiRedstone);
    }

    private static void RegisterRedstone()
    {
        PonderBook.For("pulse_extender").Add("pulse_extender", RedstoneScenes.PulseExtender);
        PonderBook.For("pulse_repeater").Add("pulse_repeater", RedstoneScenes.PulseRepeater);
        PonderBook.For("powered_latch").Add("powered_latch", RedstoneScenes.PoweredLatch);
        PonderBook.For("powered_toggle_latch").Add("powered_toggle_latch", RedstoneScenes.PoweredToggleLatch);
        PonderBook.For("analog_lever").Add("analog_lever", RedstoneScenes.AnalogLever);
        PonderBook.For("nixie_tube").Add("nixie_tube", RedstoneScenes.NixieTube);
        PonderBook.For("redstone_link").Add("redstone_link", RedstoneScenes.RedstoneLink);
        PonderBook.For("rose_quartz_lamp").Add("rose_quartz_lamp", RedstoneScenes2.RoseQuartzLamp);
        PonderBook.For("pulse_timer").Add("pulse_timer", RedstoneScenes2.PulseTimer);
        PonderBook.For("content_observer").Add("smart_observer", DetectorScenes.SmartObserver);
        PonderBook.For("stockpile_switch").Add("threshold_switch", DetectorScenes.ThresholdSwitch);
    }

    private static void RegisterPackages()
    {
        PonderBook.For("chain_conveyor").Add("high_logistics/chain_conveyor", FrogAndConveyorScenes.Conveyor);
        PonderBook.For("package_frogport").Add("high_logistics/package_frogport", FrogAndConveyorScenes.FrogPort);
        PonderBook.For(Dyed("postbox")).Add("high_logistics/package_postbox", PostboxScenes.Postbox);
        PonderBook.For("packager")
            .Add("high_logistics/packager", PackagerScenes.Packager)
            .Add("high_logistics/packager_address", PackagerScenes.PackagerAddress);
        PonderBook.For("stock_link").Add("high_logistics/stock_link", StockLinkScenes.StockLink);
        PonderBook.For("stock_ticker")
            .Add("high_logistics/stock_ticker", StockTickerScenes.StockTicker)
            .Add("high_logistics/stock_ticker_address", StockTickerScenes.StockTickerAddress);
        PonderBook.For("redstone_requester").Add("high_logistics/redstone_requester", RequesterAndShopScenes.Requester);
        PonderBook.For("repackager").Add("high_logistics/repackager", RepackagerScenes.Repackager);
        PonderBook.For(Dyed("table_cloth")).Add("high_logistics/table_cloth", TableClothScenes.TableCloth);
        PonderBook.For("andesite_table_cloth", "brass_table_cloth", "copper_table_cloth")
            .Add("high_logistics/table_cloth", TableClothScenes.TableCloth);
        PonderBook.For("factory_gauge")
            .Add("high_logistics/factory_gauge_restocker", FactoryGaugeScenes.Restocker)
            .Add("high_logistics/factory_gauge_recipe", FactoryGaugeScenes.Recipe)
            .Add("high_logistics/factory_gauge_crafting", FactoryGaugeScenes.Crafting)
            .Add("high_logistics/factory_gauge_links", FactoryGaugeScenes.Links);
    }

    private static void RegisterTrains()
    {
        PonderBook.For("track")
            .Add("train_track/placement", TrackScenes.Placement)
            .Add("train_track/portal", TrackScenes.Portal)
            .Add("train_track/chunks", TrackScenes.Chunks);
        PonderBook.For("track_station")
            .Add("train_station/assembly", TrainStationScenes.Assembly)
            .Add("train_station/schedule", TrainStationScenes.AutoSchedule);
        PonderBook.For("track_signal")
            .Add("train_signal/placement", TrainSignalScenes.Placement)
            .Add("train_signal/signaling", TrainSignalScenes.Signaling)
            .Add("train_signal/redstone", TrainSignalScenes.Redstone);
        PonderBook.For("track_observer").Add("train_observer", TrackObserverScenes.Observe);
        PonderBook.For("schedule").Add("train_schedule", TrainScenes.Schedule);
        PonderBook.For("controls").Add("train_controls", TrainScenes.Controls);
    }

    private static void RegisterDisplays()
    {
        PonderBook.For("display_link")
            .Add("display_link", DisplayScenes.Link)
            .Add("display_link_redstone", DisplayScenes.Redstone);
        PonderBook.For("display_board").Add("display_board", DisplayScenes.Board);
    }

    private static void RegisterSteam()
    {
        PonderBook.For("steam_whistle").Add("steam_whistle", SteamScenes.Whistle);
        PonderBook.For("steam_engine").Add("steam_engine", SteamScenes.Engine);
    }

    private static string[] Dyed(string name)
    {
        return Array.ConvertAll(DyeColor.ByBlockData, color => color.GetJavaName() + "_" + name);
    }
}
