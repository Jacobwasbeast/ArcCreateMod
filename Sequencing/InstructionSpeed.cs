using System;

namespace ArcCreate.Sequencing;

internal sealed class InstructionSpeed
{
    private const string KeyRoot = "create.gui.sequenced_gearshift.speed.";

    private InstructionSpeed(string name, string key, string mark, int factor)
    {
        Name = name;
        NameKey = KeyRoot + key;
        Mark = mark;
        Factor = factor;
    }

    internal static InstructionSpeed Forward { get; } = new("FORWARD", "forward", "->", 1);

    internal static InstructionSpeed[] All { get; } =
    {
        new("BACK_FAST", "back_fast", "<<", -2), new("BACK", "back", "<-", -1), Forward,
        new("FORWARD_FAST", "forward_fast", ">>", 2)
    };

    internal string Name { get; }
    internal string NameKey { get; }
    internal string Mark { get; }
    internal int Factor { get; }

    internal static InstructionSpeed Of(string name)
    {
        return Array.Find(All, speed => speed.Name == name) ?? Forward;
    }
}
