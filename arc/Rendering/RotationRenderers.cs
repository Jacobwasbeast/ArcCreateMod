using Arc.Api.Client.Rendering;
using ArcCreate.ChainConveyors;
using ArcCreate.ChainConveyors.Packages;
using ArcCreate.Relays;
using ArcCreate.Rendering.Connected;
using ArcCreate.Steam;

namespace ArcCreate.Rendering;

internal static class RotationRenderers
{
    internal static void Register(BlockEntityRendererRegistry renderers)
    {
        renderers.Register(CreateRotation.SplitShaftType, dispatcher => new ShaftHalvesRenderer());
        renderers.Register(CreateRotation.SequencerType, dispatcher => new ShaftHalvesRenderer());
        renderers.Register(CreateRotation.ChainDriveType, dispatcher => new RelayRenderer());
        renderers.Register(CreateRotation.ChainGearshiftType, dispatcher => new RelayRenderer());
        renderers.Register(CreateRotation.ChainConveyorType, dispatcher => new ChainConveyorRenderer());
        renderers.Register(CreateRotation.LargeWaterWheelType, dispatcher => new WaterWheelRenderer());
        renderers.Register(CreateRotation.ValveHandleType, dispatcher => new ValveHandleRenderer());
        renderers.Register(CreateRotation.SpeedControllerType, dispatcher => new SpeedControllerRenderer());
        renderers.Register(CreateRotation.SpeedometerType,
            dispatcher => new GaugeRenderer(RotationParts.SpeedometerHead));
        renderers.Register(CreateRotation.StressometerType,
            dispatcher => new GaugeRenderer(RotationParts.StressometerHead));
        renderers.Register(CreateRotation.FlywheelType, dispatcher => new FlywheelRenderer());
        renderers.Register(CreateRotation.TurntableType, dispatcher => new TurntableRenderer());
        renderers.Register(CreateSteam.EngineType, dispatcher => new SteamEngineRenderer());
        renderers.Register(CreateSteam.PoweredShaftType, dispatcher => new PoweredShaftRenderer());
        renderers.Register(CreateSteam.WhistleType, dispatcher => new WhistleRenderer());
        RotationJoinings.Register();
        ChainOutlines.Register();
        ChainControls.Register();
        ChainBoxMotions.Register();
    }
}
