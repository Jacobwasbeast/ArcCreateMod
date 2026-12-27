using System.Collections.Generic;
using ArcCreate.Notices;
using ArcCreate.Trains.Driving;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Schedules.Settings;
using ConsolesForever.Items;

namespace ArcCreate.Trains.Schedules.Instructions;

internal sealed class ThrottleInstruction : Instruction
{
    private const int Least = 5;
    private const int Full = 100;
    private const int Step = 5;

    private static readonly string[] s_hints = { InstructionKeys + "throttle_edit_box_1" };

    private readonly NumberSetting _throttle;

    internal ThrottleInstruction()
        : this(new NumberSetting("Value", InstructionKeys + "throttle_edit_box", Least, Full, Full, Step)
        {
            Suffix = "%"
        })
    {
    }

    private ThrottleInstruction(NumberSetting throttle) : base("throttle", throttle)
    {
        _throttle = throttle;
    }

    internal override ItemInstance Icon => new(CreateDriving.Controls);
    internal override string Summary => Phrase.Of(InstructionKeys + "throttle.summary", _throttle.Print());
    internal override IReadOnlyList<string> Hints => s_hints;

    internal override Route Start(Train train)
    {
        train.Engine.Throttle = _throttle.Value / (double)Full;
        train.Runner.Continue();
        return null;
    }
}
