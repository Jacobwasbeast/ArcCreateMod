using System.Collections.Generic;
using Arc.Api.Client.Models;
using ArcCreate.Packages;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Packages;

internal static class PackageParts
{
    private static readonly Dictionary<PackageItem, SpinningPart> s_boxes = new();
    private static readonly Dictionary<PackageItem, SpinningPart> s_riggings = new();

    internal static SpinningPart PackagerTray { get; } = new("block/packager/tray", Direction.North);
    internal static SpinningPart RepackagerTray { get; } = new("block/repackager/tray", Direction.North);
    internal static SpinningPart OpenHatch { get; } = new("block/packager/hatch_open", Direction.South);
    internal static SpinningPart ClosedHatch { get; } = new("block/packager/hatch_closed", Direction.South);

    internal static void Load(ModelLoadingContext context)
    {
        s_boxes.Clear();
        s_riggings.Clear();
        PackagerTray.Request(context);
        RepackagerTray.Request(context);
        OpenHatch.Request(context);
        ClosedHatch.Request(context);
        Add(context, PackageStyles.Standard);
        Add(context, PackageStyles.Rare);
    }

    internal static SpinningPart FindBox(PackageItem item) => s_boxes.GetValueOrDefault(item);

    internal static SpinningPart FindRigging(PackageItem item) => s_riggings.GetValueOrDefault(item);

    private static void Add(ModelLoadingContext context, IReadOnlyList<PackageItem> items)
    {
        foreach (PackageItem item in items)
        {
            s_boxes[item] = Request(context, "item/" + item.Style.Name);
            s_riggings[item] = Request(context, item.Style.RiggingModel);
        }
    }

    private static SpinningPart Request(ModelLoadingContext context, string model)
    {
        var part = new SpinningPart(model, Direction.North);
        part.Request(context);
        return part;
    }
}
