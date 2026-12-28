using System;
using System.Collections.Generic;
using Arc.Api.Networking;
using ConsolesForever.Nbt;

namespace ArcCreate.Sequencing;

internal sealed class Sequence
{
    internal const int MostSteps = 5;
    private const string StepsTag = "Instructions";
    private const int CompoundType = 10;

    private readonly List<Instruction> _steps = new(MostSteps);

    internal Sequence()
    {
        _steps.Add(new Instruction(InstructionType.TurnAngle));
        _steps.Add(new Instruction(InstructionType.End));
    }

    internal Sequence(Sequence copied)
    {
        _steps.AddRange(copied._steps);
    }

    internal int Count => _steps.Count;

    internal Instruction Get(int index) => index >= 0 && index < _steps.Count ? _steps[index] : null;

    internal void Set(int index, Instruction step)
    {
        _steps[index] = step;
        int next = index + 1;
        if (step.Type == InstructionType.End)
            _steps.RemoveRange(next, _steps.Count - next);
        else if (next == _steps.Count && next < MostSteps)
            _steps.Add(new Instruction(InstructionType.End));
    }

    internal void Load(CompoundTag tag)
    {
        ListTag list = tag.GetList(StepsTag, CompoundType);
        if (list.Size() == 0)
            return;
        _steps.Clear();
        for (int i = 0; i < Math.Min(list.Size(), MostSteps); i++)
            _steps.Add(Instruction.Load(list.GetCompound(i)));
    }

    internal void Save(CompoundTag tag)
    {
        var list = new ListTag();
        foreach (Instruction step in _steps)
            list.Add(step.Save());
        tag.Put(StepsTag, list);
    }

    internal PacketByteBuf Write(PacketByteBuf buffer)
    {
        buffer.WriteVarInt(_steps.Count);
        foreach (Instruction step in _steps)
            buffer.WriteVarInt(Array.IndexOf(InstructionType.All, step.Type))
                .WriteVarInt(Array.IndexOf(InstructionSpeed.All, step.Speed)).WriteVarInt(step.Value);
        return buffer;
    }

    internal static Sequence Read(PacketByteBuf buffer)
    {
        int count = buffer.ReadVarInt();
        if (count is < 1 or > MostSteps)
            return null;
        var sequence = new Sequence();
        sequence._steps.Clear();
        for (int i = 0; i < count; i++)
        {
            int type = buffer.ReadVarInt();
            int speed = buffer.ReadVarInt();
            int value = buffer.ReadVarInt();
            if (type < 0 || type >= InstructionType.All.Length || speed < 0 || speed >= InstructionSpeed.All.Length)
                return null;
            sequence._steps.Add(new Instruction(InstructionType.All[type], InstructionSpeed.All[speed], value)
                .Checked());
        }

        return sequence;
    }
}
