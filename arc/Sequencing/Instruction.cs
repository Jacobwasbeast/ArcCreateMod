using System;
using ConsolesForever.Nbt;

namespace ArcCreate.Sequencing;

internal sealed record Instruction(InstructionType Type, InstructionSpeed Speed, int Value)
{
    private const string TypeTag = "Type";
    private const string SpeedTag = "Modifier";
    private const string ValueTag = "Value";

    internal Instruction(InstructionType type) : this(type, InstructionSpeed.Forward, type.Start)
    {
    }

    internal int Factor => Type.IsTurning ? Speed.Factor : 0;

    internal int GetDuration(float progress, float speed) => Type.GetDuration(Value - progress, speed * Speed.Factor);

    internal Instruction Checked()
    {
        return this with { Value = Type.ValueKey == null ? 0 : Math.Clamp(Value, 1, Type.Highest) };
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutString(TypeTag, Type.Name);
        tag.PutString(SpeedTag, Speed.Name);
        tag.PutInt(ValueTag, Value);
        return tag;
    }

    internal static Instruction Load(CompoundTag tag)
    {
        return new Instruction(InstructionType.Of(tag.GetString(TypeTag)), InstructionSpeed.Of(tag.GetString(SpeedTag)),
            tag.GetInt(ValueTag)).Checked();
    }
}
