using Arc.Api.Event.Lifecycle;
using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Elevators;
using ArcCreate.Contraptions.Mounted;
using ArcCreate.Decoration.Clocks;
using ArcCreate.Equipment.Backtanks;
using ArcCreate.Fluids.Hoses;
using ArcCreate.Fluids.Pipes;
using ArcCreate.Logistics;
using ArcCreate.Packages;
using ArcCreate.Packages.Ports;
using ArcCreate.Redstone.DisplayLinks;
using ArcCreate.Relays;
using ArcCreate.Steam;
using ArcCreate.Stock.Gauges;
using ArcCreate.Trains.Stations;
using ConsolesForever.Server;
using ConsolesForever.Server.Players;

namespace ArcCreate.Advancements;

internal static class CreateAdvancements
{
    private const int SearchInterval = 10;

    private static int s_untilSearch;

    internal static void Register()
    {
        SentAwards.Register();
        MachineBuilders.Register();
        AndesiteAdvancements.Register();
        LogisticsAdvancements.Register();
        CopperAdvancements.Register();
        BrassAdvancements.Register();
        TrainAdvancements.Register();
        GaugeWatch.Register();
        RememberBuilders();
        ServerTickEvents.EndServerTick.Register(Tick);
    }

    private static void RememberBuilders()
    {
        MachineBuilders.Add(CreateMod.FanType, CreateMod.PressType, CreateMod.MixerType, CreateMod.MillstoneType,
            CreateMod.FunnelType, CreateMod.ChuteType, CreateMod.CrushingWheelType, CreateMod.WaterWheelType,
            CreateMod.PumpType, CreateMod.PipeType, CreateMod.SpoutType, CreateMod.ItemDrainType, CreateMod.TankType,
            CreateMod.CreativeTankType);
        MachineBuilders.Add(CreatePipes.GlassType, CreatePipes.SmartType, CreateHoses.PulleyType,
            CreateMachines.SawType, CreateMachines.DeployerType, CreateMachines.CrafterType, CreateMachines.ArmType,
            CreateLogistics.SmartChuteType, CreateLogistics.EjectorType, CreateRotation.LargeWaterWheelType,
            CreateRotation.SpeedControllerType, CreateSteam.EngineType, CreateSteam.WhistleType,
            CreateBacktanks.BacktankType, CreateActors.ItemInterfaceType, CreateActors.FluidInterfaceType);
        MachineBuilders.Add(CreateContraptions.MechanicalBearingType, CreateContraptions.WindmillBearingType,
            CreateContraptions.ClockworkBearingType, CreateContraptions.PistonType,
            CreateContraptions.RopePulleyType, CreateContraptions.GantryCarriageType, CreateElevators.PulleyType,
            CreateMounted.AssemblerType, CreatePackages.PackagerType, CreatePackages.RepackagerType,
            CreatePorts.FrogportType, CreateGauges.GaugeType, CreateDisplayLinks.LinkType, CreateClocks.ClockType,
            CreateStations.StationType);
    }

    private static void Tick(MinecraftServer server)
    {
        if (--s_untilSearch > 0)
            return;
        s_untilSearch = SearchInterval;
        foreach (ServerPlayer player in server.Players.Players)
        {
            AndesiteAdvancements.Root.AwardTo(player);
            CollectedItems.Search(player);
            HeldGrips.Search(player);
            GaugeWatch.Search(player);
        }
    }
}
