using System;
using ConsolesForever.Nbt;

namespace ArcCreate.Kinetics;

internal sealed class TurnLimit
{
    private const string Tag = "SequencedLimit";
    private const float Unlimited = -1.0f;

    private float _left = Unlimited;

    internal void Follow(KineticBlockEntity source, TurnUnit unit)
    {
        _left = source.TurnGoal is { } target && target.Unit == unit
            ? target.GetAmount(source.TheoreticalSpeed)
            : Unlimited;
    }

    internal void Clear() => _left = Unlimited;

    internal float Clamp(float amount) => _left < 0.0f ? amount : Math.Clamp(amount, -_left, _left);

    internal bool Use(float amount)
    {
        if (_left <= 0.0f)
            return false;
        _left = Math.Max(0.0f, _left - Math.Abs(amount));
        return _left == 0.0f;
    }

    internal void Save(CompoundTag tag)
    {
        if (_left >= 0.0f)
            tag.PutFloat(Tag, _left);
    }

    internal void Load(CompoundTag tag) => _left = tag.Contains(Tag) ? tag.GetFloat(Tag) : Unlimited;
}
