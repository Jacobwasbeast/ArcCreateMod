using ArcCreate.Equipment.Goggles.Info;

namespace ArcCreate.Gauges;

internal sealed class StressLevel
{
    private const float MediumShare = 0.5f;
    private const float HighShare = 0.75f;

    private static readonly StressLevel s_low = new("low", 1, InfoColour.Green);
    private static readonly StressLevel s_medium = new("medium", 2, InfoColour.Yellow);
    private static readonly StressLevel s_high = new("high", 3, InfoColour.Gold);
    private static readonly StressLevel s_overstressed = new("overstressed", 3, InfoColour.Red);

    private StressLevel(string name, int bars, uint textColour)
    {
        NameKey = "create.tooltip.stressImpact." + name;
        Bars = bars;
        TextColour = textColour;
    }

    internal string NameKey { get; }
    internal int Bars { get; }
    internal uint TextColour { get; }

    internal static StressLevel Of(float share)
    {
        if (share > 1.0f)
            return s_overstressed;
        if (share > HighShare)
            return s_high;
        return share > MediumShare ? s_medium : s_low;
    }
}
