using Arc.Api.Client.Models;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal static class RotationParts
{
    internal static SpinningPart BoilerGauge { get; } = new("block/steam_engine/gauge", Direction.East);
    internal static SpinningPart BoilerNeedle { get; } = new("block/steam_engine/gauge_dial", Direction.East);

    internal static SpinningPart ControllerBracket { get; } =
        new("block/rotation_speed_controller/bracket", Direction.North);

    internal static SpinningPart ConveyorGuard { get; } = new("block/chain_conveyor/guard", Direction.UP);
    internal static SpinningPart ConveyorShaft { get; } = new("block/chain_conveyor/shaft", Direction.UP);
    internal static SpinningPart ConveyorWheel { get; } = new("block/chain_conveyor/wheel", Direction.UP);

    internal static SpinningPart EngineConnector { get; } =
        new("block/steam_engine/shaft_connector", Direction.UP);

    internal static SpinningPart EngineLinkage { get; } = new("block/steam_engine/linkage", Direction.UP);
    internal static SpinningPart EnginePiston { get; } = new("block/steam_engine/piston", Direction.UP);
    internal static SpinningPart Flywheel { get; } = new("block/flywheel/block", Direction.UP);
    internal static SpinningPart GaugeDial { get; } = new("block/gauge/dial", Direction.East);
    internal static SpinningPart PoweredShaft { get; } = new("block/powered_shaft", Direction.UP);
    internal static SpinningPart SpeedometerHead { get; } = new("block/gauge/speedometer/head", Direction.East);
    internal static SpinningPart StressometerHead { get; } = new("block/gauge/stressometer/head", Direction.East);
    internal static SpinningPart Turntable { get; } = new("block/turntable", Direction.UP);

    internal static void Request(ModelLoadingContext context)
    {
        foreach (SpinningPart part in new[]
                 {
                     BoilerGauge, BoilerNeedle, ControllerBracket, ConveyorGuard, ConveyorShaft, ConveyorWheel,
                     EngineConnector, EngineLinkage, EnginePiston, Flywheel, GaugeDial, PoweredShaft,
                     SpeedometerHead, StressometerHead, Turntable
                 })
            part.Request(context);
        ValveHandleRenderer.Request(context);
        WhistleRenderer.Request(context);
    }
}
