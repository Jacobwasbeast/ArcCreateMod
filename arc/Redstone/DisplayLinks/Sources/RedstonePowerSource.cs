using System;
using System.Globalization;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Blocks.States;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal sealed class RedstonePowerSource : ShareSource
{
    private const float FullPower = 15.0f;

    internal RedstonePowerSource() : base("redstone_power",
        new DisplayOption(ModeName, KeyPrefix + "redstone_power.display", KeyPrefix + "redstone_power.number",
            KeyPrefix + "redstone_power.progress_bar"))
    {
    }

    protected override string Describe(DisplayContext context, DisplaySpace space, float share)
    {
        return ((int)MathF.Round(share * FullPower)).ToString(CultureInfo.InvariantCulture);
    }

    protected override float? ReadShare(DisplayContext context)
    {
        BlockState state = context.Level.GetBlockState(context.SourcePos);
        int own = state.GetBlock() is TargetBlock ? state.GetValue(TargetBlock.OutputPower) : 0;
        return Math.Max(context.Level.GetDirectSignalTo(context.SourcePos), own) / FullPower;
    }

    protected override bool ShowsBar(DisplayContext context) => context.Config.GetInt(ModeName) != 0;
}
