using System;
using ConsolesForever.Nbt;

namespace ArcCreate.Kinetics;

internal sealed class TurnLimit
{
    private const string Tag = "SequencedLimit";
    private const float Unlimited = -1.0f;

    internal float Left { get; set; } = Unlimited;

    internal void Follow(KineticBlockEntity source, TurnUnit unit)
    {
        Left = source.TurnGoal is { } target && target.Unit == unit
            ? target.GetAmount(source.TheoreticalSpeed)
            : Unlimited;
    }

    internal void Clear() => Left = Unlimited;

    internal float Clamp(float amount) => Left < 0.0f ? amount : Math.Clamp(amount, -Left, Left);

    internal bool Use(float amount)
    {
        if (Left <= 0.0f)
            return false;
        Left = Math.Max(0.0f, Left - Math.Abs(amount));
        return Left == 0.0f;
    }

    internal void Save(CompoundTag tag)
    {
        if (Left >= 0.0f)
            tag.PutFloat(Tag, Left);
    }

    internal void Load(CompoundTag tag) => Left = tag.Contains(Tag) ? tag.GetFloat(Tag) : Unlimited;
}
