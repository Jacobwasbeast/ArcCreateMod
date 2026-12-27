using System;

namespace ArcCreate.Kinetics;

internal sealed class SpeedLevel
{
    internal const float MediumSpeed = 30.0f;
    internal const float FastSpeed = 100.0f;

    private static readonly SpeedLevel s_none = new(0x000000, 0);
    private static readonly SpeedLevel s_slow = new(0x22ff22, 10);
    private static readonly SpeedLevel s_medium = new(0x0084ff, 20);
    private static readonly SpeedLevel s_fast = new(0xff55ff, 30);

    private SpeedLevel(int colour, int particleSpeed)
    {
        Colour = colour;
        ParticleSpeed = particleSpeed;
    }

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
