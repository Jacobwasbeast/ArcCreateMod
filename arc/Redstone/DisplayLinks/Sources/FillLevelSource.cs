using System;
using ArcCreate.Redstone.Detectors;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal sealed class FillLevelSource : ShareSource
{
    internal FillLevelSource() : base("fill_level",
        new DisplayOption(ModeName, KeyPrefix + "fill_level.display", KeyPrefix + "fill_level.percent",
            KeyPrefix + "fill_level.progress_bar"))
    {
    }

    protected override float? ReadShare(DisplayContext context)
    {
        if (context.SourceEntity is not ThresholdSwitchBlockEntity threshold)
            return null;
        int room = threshold.Highest - threshold.Lowest;
        return room <= 0 ? 0.0f : Math.Max(0.0f, (float)(threshold.Amount - threshold.Lowest) / room);
    }

    protected override bool ShowsBar(DisplayContext context) => context.Config.GetInt(ModeName) != 0;
}
