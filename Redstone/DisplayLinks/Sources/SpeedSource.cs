using System;
using ArcCreate.Gauges;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal sealed class SpeedSource : LineSource
{
    private const string DirectionName = "Directional";

    internal SpeedSource() : base("kinetic_speed",
        new DisplayOption(DirectionName, null, KeyPrefix + "kinetic_speed.absolute",
            KeyPrefix + "kinetic_speed.directional"))
    {
    }

    protected override string ReadLine(DisplayContext context, DisplaySpace space)
    {
        if (context.SourceEntity is not SpeedometerBlockEntity gauge)
            return DisplayNumbers.Format(0.0);
        float speed = context.Config.GetInt(DirectionName) == 0 ? Math.Abs(gauge.Speed) : gauge.Speed;
        return DisplayNumbers.Format(speed) + " " + Translate("create.generic.unit.rpm");
    }

    protected override LineStyle GetStyle(DisplayContext context, string line) => LineStyle.Number;
}
