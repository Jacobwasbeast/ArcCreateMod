using Arc.Api.Client.Models;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Trains;

internal static class BogeyParts
{
    private const string Folder = "block/track/bogey/";
    private const float BeltWidth = 16.0f;
    private const float BeltHeight = 32.0f;

    internal static SpinningPart Frame { get; } = new(Folder + "bogey_frame", Direction.UP);
    internal static SpinningPart SmallWheels { get; } = new(Folder + "bogey_wheel", Direction.UP);
    internal static SpinningPart Drive { get; } = new(Folder + "bogey_drive", Direction.UP);
    internal static SpinningPart Piston { get; } = new(Folder + "bogey_drive_piston", Direction.UP);
    internal static SpinningPart LargeWheels { get; } = new(Folder + "bogey_drive_wheel", Direction.UP);
    internal static SpinningPart Pin { get; } = new(Folder + "bogey_drive_wheel_pin", Direction.UP);
    internal static SpinningPart CouplingHead { get; } = new(Folder + "coupling_head", Direction.UP);
    internal static SpinningPart CouplingCable { get; } = new(Folder + "coupling_cable", Direction.UP);
    internal static ScrollingSurface Belt { get; } = new(Folder + "bogey_drive_belt", BeltWidth, BeltHeight);
    internal static StandaloneTexture BeltTexture { get; } = new("block/bogey/belt_scroll");

    internal static void Request(ModelLoadingContext context)
    {
        foreach (SpinningPart part in new[]
                     { Frame, SmallWheels, Drive, Piston, LargeWheels, Pin, CouplingHead, CouplingCable })
            part.Request(context);
        Belt.Request(context);
    }
}
