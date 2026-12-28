using Arc.Api.Client.Models;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Tracks;

internal sealed class LampParts
{
    private const string Folder = "block/track_signal/";

    internal LampParts(string color, bool isLong)
    {
        Glow = new SpinningPart(Folder + color + "_glow", Direction.UP);
        Tube = new SpinningPart(Folder + color + "_tube", Direction.UP);
        IsLong = isLong;
    }

    internal SpinningPart Glow { get; }
    internal SpinningPart Tube { get; }
    internal bool IsLong { get; }

    internal void Request(ModelLoadingContext context)
    {
        Glow.Request(context);
        Tube.Request(context);
    }
}
