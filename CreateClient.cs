using System.Collections.Generic;
using Arc;
using Arc.Api.BlockEntities;
using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Models;
using Arc.Api.Client.Networking;
using Arc.Api.Client.Particles;
using Arc.Api.Client.Rendering;
using Arc.Api.Client.Screen;
using Arc.Api.Util;
using ArcCreate.Decoration.Bells;
using ArcCreate.Equipment.Toolboxes;
using ArcCreate.Fluids.Liquids;
using ArcCreate.Fluids.Tanks;
using ArcCreate.Kinetics;
using ArcCreate.Notices;
using ArcCreate.Packages.Ports;
using ArcCreate.Ponder;
using ArcCreate.Ponder.Menus;
using ArcCreate.Redstone.Controllers;
using ArcCreate.Rendering;
using ArcCreate.Rendering.Carts;
using ArcCreate.Rendering.Contraptions;
using ArcCreate.Rendering.Equipment;
using ArcCreate.Rendering.Hud;
using ArcCreate.Rendering.Packages;
using ArcCreate.Rendering.Souls;
using ArcCreate.Rendering.Stock;
using ArcCreate.Rendering.Tracks;
using ArcCreate.Rendering.Trains;
using ArcCreate.Screens;
using ArcCreate.Screens.Gauges;
using ArcCreate.Screens.Packages;
using ArcCreate.Screens.Schedules;
using ArcCreate.Screens.Stock;
using ArcCreate.Screens.Trains;
using ArcCreate.Settings.Client;
using ArcCreate.Soundscapes;
using ArcCreate.Steam;
using ArcCreate.Steam.Whistles;
using ArcCreate.Trains.Graph;
using ArcCreate.Turntables;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Items;

namespace ArcCreate;

public sealed class CreateClient : IClientModInitializer
{
    public void OnInitializeClient()
    {
        ModelLoadingRegistry.Register(SpinningParts.Load);
        DecorationRenderers.Register();
        RedstoneRenderers.Register();
        EquipmentRenderers.Register();
        RedstonePrompts.Register();
        TrackPrompts.Register();
        TargetPrompts.Register();
        ControllerControls.Register();
        ScreenRegistry.Register(CreateControllers.MenuType,
            (handler, inventory, title) => new ControllerScreen(handler, inventory, title));
        ScreenRegistry.Register(CreateToolboxes.MenuType,
            (handler, inventory, title) => new ToolboxScreen(handler, inventory, title));
        ScreenRegistry.Register(CreatePorts.MenuType,
            (handler, inventory, title) => new PortScreen(handler, inventory, title));
        LinkModels(CreateRegistry.Items);
        LinkModels(CreateRegistry.BuildingItems);
        LinkModels(CreateRegistry.UnlistedItems);
        ItemViews.Register();
        PlacedItem.Register(CreateMod.Wrench, "item/wrench/item", "item/wrench/gear");
        PolishedItem.Register(CreateMod.Sandpaper);
        PolishedItem.Register(CreateMod.RedSandpaper);
        ClientTickEvents.EndClientTick.Register(game =>
        {
            if (!game.AppPaused)
                RotationClock.Tick();
        });
        ClientTickEvents.EndClientTick.Register(SoundscapeMixer.Tick);
        SoundscapeMixer.Start();
        ClientOptions.Register();
        ClientTickEvents.EndClientTick.Register(TurntableView.Tick);
        CreateScreens.Register();
        StockScreens.Register();
        GaugeScreens.Register();
        TrainScreens.Register();
        ScheduleScreens.Register();
        PonderScreens.Register();
        PonderScenes.Register();
        StockPrompts.Register();
        WhistleBlockEntity.Blowing += WhistleVoices.Sustain;
        ClientTickEvents.EndWorldTick.Register(SoulPulses.Tick);
        ClientPlayConnectionEvents.Disconnect.Register((handler, client) => SoulPulses.Clear());
        BlockEntityRendererRegistry renderers = BlockEntityRendererRegistry.Instance;
        renderers.Register(CreateMod.RelayType, dispatcher => new RelayRenderer());
        renderers.Register(CreateMod.GearboxType, dispatcher => new ShaftHalvesRenderer());
        renderers.Register(CreateMod.CreativeMotorType, dispatcher => new MotorRenderer());
        renderers.Register(CreateMod.HandCrankType, dispatcher => new HandCrankRenderer());
        renderers.Register(CreateMod.WaterWheelType, dispatcher => new WaterWheelRenderer());
        renderers.Register(CreateMod.MillstoneType, dispatcher => new MillstoneRenderer());
        renderers.Register(CreateMod.CrushingWheelType, dispatcher => new CrushingWheelRenderer());
        renderers.Register(CreateMod.PressType, dispatcher => new PressRenderer());
        renderers.Register(CreateMod.MixerType, dispatcher => new MixerRenderer());
        renderers.Register(CreateMod.BasinType, dispatcher => new BasinRenderer());
        renderers.Register(CreateMod.FanType, dispatcher => new FanRenderer());
        renderers.Register(CreateMod.BeltType, dispatcher => new BeltRenderer());
        renderers.Register(CreateMod.BurnerType, dispatcher => new BurnerRenderer());
        renderers.Register(CreateMod.PumpType, dispatcher => new PumpRenderer());
        renderers.Register(CreateMod.ValveType, dispatcher => new ValveRenderer());
        renderers.Register(CreateMod.SpoutType, dispatcher => new SpoutRenderer());
        renderers.Register(CreateMod.ItemDrainType, dispatcher => new ItemDrainRenderer());
        renderers.Register(CreateMod.ChuteType, dispatcher => new ChuteRenderer());
        renderers.Register(CreateMod.FunnelType, dispatcher => new FunnelRenderer());
        renderers.Register(CreateMod.TunnelType, dispatcher => new TunnelRenderer());
        renderers.Register(CreateMod.BrassTunnelType, dispatcher => new TunnelRenderer());
        BlockEntityRenderData.Register(CreateMod.BrassTunnelType, tunnel => tunnel.JoinedSides);
        BlockEntityRenderData.Register(CreateMod.RelayType, relay => relay.Bracket.State);
        BlockEntityRenderData.Register(CreateMod.PipeType, pipe => pipe.Bracket.State);
        BlockEntityRenderData.Register(CreateMod.VaultType, vault => vault.ControllerPos);
        renderers.Register(CreateMod.DepotType, dispatcher => new DepotRenderer());
        RotationRenderers.Register(renderers);
        PipeRenderers.Register(renderers);
        LogisticsRenderers.Register(renderers);
        MachineRenderers.Register(renderers);
        TrackRenderers.Register(renderers);
        TrainRenderers.Register(renderers);
        PackageRenderers.Register(renderers);
        StockRenderers.Register(renderers);
        SchematicRenderers.Register(renderers);
        AssemblyTooltip.Register();
        CrafterEdgeOutline.Register();
        ArmOutlines.Register();
        foreach (BlockEntityType<TankBlockEntity> type in new[] { CreateMod.TankType, CreateMod.CreativeTankType })
        {
            renderers.Register(type, dispatcher => new TankRenderer());
            BlockEntityRenderData.Register(type, tank => tank.ControllerPos);
        }

        foreach (LiquidBlock fluid in CreateFluids.All)
        {
            string art = CreateMod.Id + ":fluid/" + Block.BlockRegistry.GetKey(fluid).Path;
            FluidRenderHandlerRegistry.Register(
                new FluidRenderHandler(new Identifier(art + "_still"), new Identifier(art + "_flow")), fluid);
        }

        RailTints.Register();
        CompoundTints.Register();
        ClientNotices.Register();
        ClientRailway.Register();
        ClientContraptions.Register();
        RelocationPrompts.Register();
        PlacementCosts.Register();
        CouplingPainter.Register();
        CouplingSelection.Register();
        ParticleFactoryRegistry.Instance.Register(CreateMod.AirFlow, sprites => new AirFlowProvider(sprites));
        ParticleFactoryRegistry.Instance.Register(CreateMod.ChuteAir, sprites => new ChuteAirProvider(sprites));
        ParticleFactoryRegistry.Instance.Register(CreateMod.SpinRing, sprites => new SpinRingProvider(sprites));
        ParticleFactoryRegistry.Instance.Register(CreateSteam.Jet, sprites => new SteamJetProvider(sprites));
        ParticleFactoryRegistry.Instance.Register(CreateBells.Soul, sprites => new SoulProvider(sprites));
        ParticleFactoryRegistry.Instance.Register(CreateBells.SoulBase, sprites => new SoulBaseProvider(sprites));
        ParticleFactoryRegistry.Instance.Register(CreateMod.FluidDrop, new FluidDropProvider());
    }

    private static void LinkModels(List<Item> items)
    {
        foreach (Item item in items)
        {
            var model = new Identifier(Item.ItemRegistry.GetKey(item).Prefixed("item"));
            ItemModelRegistry.RegisterModel(item, model);
            ItemViews.Add(item, model);
        }
    }
}
