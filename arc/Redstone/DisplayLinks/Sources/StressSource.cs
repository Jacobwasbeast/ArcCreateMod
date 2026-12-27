using ArcCreate.Gauges;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal sealed class StressSource : ShareSource
{
    private const int Bar = 0;
    private const int Percent = 1;
    private const int Current = 2;
    private const int Highest = 3;

    internal StressSource() : base("kinetic_stress",
        new DisplayOption(ModeName, KeyPrefix + "kinetic_stress.display", KeyPrefix + "kinetic_stress.progress_bar",
            KeyPrefix + "kinetic_stress.percent", KeyPrefix + "kinetic_stress.current",
            KeyPrefix + "kinetic_stress.max", KeyPrefix + "kinetic_stress.remaining"))
    {
    }

    protected override string Describe(DisplayContext context, DisplaySpace space, float share)
    {
        return context.Config.GetInt(ModeName) == Percent
            ? base.Describe(context, space, share)
            : DisplayNumbers.Format(share) + (space.IsBoard ? " " : "") + Translate("create.generic.unit.stress");
    }

    protected override float? ReadShare(DisplayContext context)
    {
        if (context.SourceEntity is not StressometerBlockEntity gauge)
            return null;
        if (gauge.Capacity == 0.0f)
            return 0.0f;
        return context.Config.GetInt(ModeName) switch
        {
            Bar or Percent => gauge.Stress / gauge.Capacity,
            Current => gauge.Stress,
            Highest => gauge.Capacity,
            _ => gauge.Capacity - gauge.Stress
        };
    }

    protected override bool ShowsBar(DisplayContext context) => context.Config.GetInt(ModeName) == Bar;
}
