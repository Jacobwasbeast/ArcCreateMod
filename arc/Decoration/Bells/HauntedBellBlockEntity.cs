using System;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Sounds;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Decoration.Bells;

public sealed class HauntedBellBlockEntity : TollingBellBlockEntity
{
    internal const int WakeEvent = 2;
    private const int PulseDistance = 10;
    private const int RechargeTicks = 65;
    private const int EffectLength = 20;
    private const float EffectChance = 0.25f;
    private const float WhisperVolume = 0.6f;
    private const float WhisperShare = 0.4f;
    private const float WhisperLimit = 0.9f;
    private const float SoundRange = 16.0f;
    private const double SoulSpread = 0.04;
    private const double SoulRise = 0.1;

    private int _effectTicks;

    internal override bool CanRing => !IsRinging || RingingTicks >= RechargeTicks;

    public override ulong GetType() => CreateBells.HauntedType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new HauntedBellBlockEntity();
        Clone(copy);
        return copy;
    }

    public override bool TriggerEvent(int id, int param)
    {
        if (id != WakeEvent)
            return base.TriggerEvent(id, param);
        _effectTicks = EffectLength;
        return true;
    }

    public override void Tick()
    {
        base.Tick();
        if (_effectTicks <= 0)
            return;
        _effectTicks--;
        if (Level.IsClientSide && Level.Random.NextFloat() <= EffectChance)
            ShowSoul(Level.Random);
    }

    protected override void OnRing()
    {
        _effectTicks = EffectLength;
        if (Level.IsClientSide)
            SoulPulses.Add(Level, Pos, PulseDistance);
    }

    private void ShowSoul(Random random)
    {
        Level.AddParticle(ParticleType.ParticleSoul, Pos.X + random.NextDouble(), Pos.Y + 0.5,
            Pos.Z + random.NextDouble(), (random.NextDouble() - 0.5) * SoulSpread, SoulRise,
            (random.NextDouble() - 0.5) * SoulSpread, Array.Empty<int>());
        if (random.NextFloat() * WhisperShare + random.NextFloat() > WhisperLimit)
            Level.PlayLocalSound(Pos.X + 0.5, Pos.Y + 0.5, Pos.Z + 0.5, SoundEvents.SoulEscape, SoundSource.Blocks,
                WhisperVolume, WhisperVolume + random.NextFloat() * WhisperShare, false, SoundRange);
    }
}
