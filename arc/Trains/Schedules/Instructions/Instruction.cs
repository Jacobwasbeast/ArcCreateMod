using ArcCreate.Trains.Running;
using ArcCreate.Trains.Schedules.Settings;

namespace ArcCreate.Trains.Schedules.Instructions;

internal abstract class Instruction : SchedulePart
{
    protected const string InstructionKeys = Keys + "instruction.";

    protected Instruction(string name, params PartSetting[] settings) : base(name, settings)
    {
    }

    internal virtual bool HasWait => false;

    internal abstract Route Start(Train train);
}
