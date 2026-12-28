using System;
using ConsolesForever.Nbt;

namespace ArcCreate.Kinetics;

internal readonly record struct TurnTarget(TurnUnit Unit, float PerSpeed)
{
    private const string Tag = "Sequence";
    private const string UnitTag = "Mode";
    private const string ValueTag = "Value";

    internal static TurnTarget At(TurnUnit unit, float amount, float speed)
    {
        return new TurnTarget(unit, speed == 0.0f ? 0.0f : amount / speed);
    }

    internal float GetAmount(float speed) => Math.Abs(PerSpeed * speed);

    internal static void Save(CompoundTag tag, TurnTarget? target)
    {
        if (target is not { } saved)
            return;
        var entry = new CompoundTag();
        entry.PutByte(UnitTag, (byte)saved.Unit);
        entry.PutFloat(ValueTag, saved.PerSpeed);
        tag.Put(Tag, entry);
    }

    internal static void Forget(CompoundTag tag) => tag.Remove(Tag);

    internal static TurnTarget? Load(CompoundTag tag)
    {
        if (!tag.Contains(Tag))
            return null;
        CompoundTag entry = tag.GetCompound(Tag);
        return new TurnTarget((TurnUnit)entry.GetByte(UnitTag), entry.GetFloat(ValueTag));
    }
}
