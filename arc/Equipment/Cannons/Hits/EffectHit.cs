using System;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Items;

namespace ArcCreate.Equipment.Cannons.Hits;

internal sealed class EffectHit : IEntityHit
{
    private readonly Func<MobEffect> _effect;
    private readonly int _amplifier;
    private readonly int _ticks;
    private readonly bool _isRecoverable;

    internal EffectHit(Func<MobEffect> effect, int level, int ticks, bool isRecoverable)
    {
        _effect = effect;
        _amplifier = level - 1;
        _ticks = ticks;
        _isRecoverable = isRecoverable;
    }

    public bool Strike(ItemInstance ammo, Entity target)
    {
        if (target.Level.IsClientSide)
            return true;
        if (target is LivingEntity living)
            living.AddEffect(new MobEffectInstance(_effect(), _ticks, _amplifier), null);
        return !_isRecoverable;
    }
}
