using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Equipment.Cannons.Hits;

internal sealed class StewHit : IEntityHit
{
    private const string EffectsTag = "Effects";
    private const string IdTag = "EffectId";
    private const string DurationTag = "EffectDuration";
    private const int DefaultDuration = 160;

    public bool Strike(ItemInstance ammo, Entity target)
    {
        if (target.Level.IsClientSide || target is not LivingEntity living || ammo.Tag == null)
            return false;
        ListTag effects = ammo.Tag.GetList(EffectsTag, Tag.TagCompound);
        for (int i = 0; i < effects.Size(); i++)
        {
            CompoundTag entry = effects.GetCompound(i);
            int duration = entry.Contains(DurationTag) ? entry.GetInt(DurationTag) : DefaultDuration;
            if (MobEffect.ById(entry.GetByte(IdTag)) is { } effect)
                living.AddEffect(new MobEffectInstance(effect, duration), null);
        }

        return false;
    }
}
