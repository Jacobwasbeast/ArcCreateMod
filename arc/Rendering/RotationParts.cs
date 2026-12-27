using Arc.Api.Client.Models;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal static class RotationParts
{
    internal static SpinningPart ControllerBracket { get; } =
        new("block/rotation_speed_controller/bracket", Direction.North);

    internal static SpinningPart Flywheel { get; } = new("block/flywheel/block", Direction.UP);
    internal static SpinningPart GaugeDial { get; } = new("block/gauge/dial", Direction.East);
    internal static SpinningPart SpeedometerHead { get; } = new("block/gauge/speedometer/head", Direction.East);
    internal static SpinningPart StressometerHead { get; } = new("block/gauge/stressometer/head", Direction.East);
    internal static SpinningPart Turntable { get; } = new("block/turntable", Direction.UP);

    internal static void Request(ModelLoadingContext context)
    {
        foreach (SpinningPart part in new[]
                 {
                     ControllerBracket, Flywheel, GaugeDial, SpeedometerHead, StressometerHead, Turntable
                 })
            part.Request(context);
        ValveHandleRenderer.Request(context);
    }
}
