using System;
using ArcCreate.Equipment.Goggles.Info;

namespace ArcCreate.Kinetics;

internal sealed class SpeedLevel
{
    internal const float MediumSpeed = 30.0f;
    internal const float FastSpeed = 100.0f;
    private const int ParticleSpeedPerBar = 10;

    private static readonly SpeedLevel s_none = new("none", 0, 0x000000, InfoColour.DarkGrey);
    private static readonly SpeedLevel s_slow = new("slow", 1, 0x22ff22, InfoColour.Green);
    private static readonly SpeedLevel s_medium = new("medium", 2, 0x0084ff, InfoColour.Aqua);
    private static readonly SpeedLevel s_fast = new("fast", 3, 0xff55ff, InfoColour.LightPurple);

    private SpeedLevel(string name, int bars, int colour, uint textColour)
    {
        NameKey = "create.tooltip.speedRequirement." + name;
        Bars = bars;
        Colour = colour;
        TextColour = textColour;
        ParticleSpeed = bars * ParticleSpeedPerBar;
    }

    internal string NameKey { get; }
    internal int Bars { get; }
    internal uint TextColour { get; }
    internal int Colour { get; }
    internal int ParticleSpeed { get; }

    internal static SpeedLevel Of(float speed)
    {
        speed = Math.Abs(speed);
        if (speed >= FastSpeed)
            return s_fast;
        if (speed >= MediumSpeed)
            return s_medium;
        return speed >= 1.0f ? s_slow : s_none;
    }
}
