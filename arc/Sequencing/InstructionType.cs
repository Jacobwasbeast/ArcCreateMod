using System;
using ArcCreate.Kinetics;

namespace ArcCreate.Sequencing;

internal sealed class InstructionType
{
    private const string KeyRoot = "create.gui.sequenced_gearshift.instruction.";
    private const float DegreesPerTick = 0.3f;
    private const float BlocksPerTick = 1.0f / 512.0f;
    private const int Overshoot = 2;
    private const int Never = -1;
    private const int SecondTicks = 20;

    private InstructionType(string name, string key, string valueKey = null)
    {
        Name = name;
        NameKey = KeyRoot + key;
        ValueKey = valueKey == null ? null : NameKey + "." + valueKey;
    }

    internal static InstructionType TurnAngle { get; } = new("TURN_ANGLE", "turn_angle", "angle")
    {
        Highest = 360, Start = 90, Unit = "\u00b0", Measure = TurnUnit.Degrees, PerTick = DegreesPerTick
    };

    internal static InstructionType TurnDistance { get; } = new("TURN_DISTANCE", "turn_distance", "distance")
    {
        Highest = 128, Start = 5, Unit = "m", Measure = TurnUnit.Blocks, PerTick = BlocksPerTick
    };

    internal static InstructionType Delay { get; } = new("DELAY", "delay", "duration")
    {
        Highest = 600, Start = 10, Unit = "t"
    };

    internal static InstructionType Await { get; } = new("AWAIT", "await");
    internal static InstructionType End { get; } = new("END", "end");

    internal static InstructionType[] All { get; } = { TurnAngle, TurnDistance, Delay, Await, End };

    internal string Name { get; }
    internal string NameKey { get; }
    internal string ValueKey { get; }
    internal int Highest { get; private init; }
    internal int Start { get; private init; }
    internal TurnUnit? Measure { get; private init; }
    internal bool IsTurning => Measure.HasValue;
    private string Unit { get; init; }
    private float PerTick { get; init; }

    internal int HighestChoice => this == Delay ? GetChoice(Highest) : Highest;

    internal int GetChoice(int value)
    {
        return this == Delay && value >= SecondTicks ? value / SecondTicks + SecondTicks - 1 : value;
    }

    internal int GetValue(int choice)
    {
        return this == Delay && choice >= SecondTicks ? (choice - SecondTicks + 1) * SecondTicks : choice;
    }

    internal string Write(int value)
    {
        return this == Delay && value >= SecondTicks ? value / SecondTicks + "s" : value + Unit;
    }

    internal float GetProgress(float speed) => IsTurning ? speed * PerTick : this == Delay ? 1.0f : 0.0f;

    internal int GetDuration(float left, float speed)
    {
        if (IsTurning)
            return speed == 0.0f ? Never : (int)MathF.Ceiling(left / (Math.Abs(speed) * PerTick)) + Overshoot;
        return this == Delay ? (int)left : Never;
    }

    internal static InstructionType Of(string name)
    {
        return Array.Find(All, type => type.Name == name) ?? End;
    }
}
