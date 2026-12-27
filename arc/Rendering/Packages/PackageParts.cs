using System.Collections.Generic;
using Arc.Api.Client.Models;
using ArcCreate.Packages;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Packages;

internal static class PackageParts
{
    private static readonly Dictionary<PackageItem, SpinningPart> s_boxes = new();

    internal static SpinningPart PackagerTray { get; } = new("block/packager/tray", Direction.North);
    internal static SpinningPart RepackagerTray { get; } = new("block/repackager/tray", Direction.North);
    internal static SpinningPart OpenHatch { get; } = new("block/packager/hatch_open", Direction.South);
    internal static SpinningPart ClosedHatch { get; } = new("block/packager/hatch_closed", Direction.South);

    internal static void Load(ModelLoadingContext context)
    {
        s_boxes.Clear();
        PackagerTray.Request(context);
        RepackagerTray.Request(context);
        OpenHatch.Request(context);
        ClosedHatch.Request(context);
        Add(context, PackageStyles.Standard);
        Add(context, PackageStyles.Rare);
    }

    internal static SpinningPart FindBox(PackageItem item) => s_boxes.GetValueOrDefault(item);

    private static void Add(ModelLoadingContext context, IReadOnlyList<PackageItem> items)
    {
        foreach (PackageItem item in items)
        {
            var part = new SpinningPart("item/" + item.Style.Name, Direction.North);
            part.Request(context);
            s_boxes[item] = part;
        }
    }
}
