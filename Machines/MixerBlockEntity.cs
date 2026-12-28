using System;
using ArcCreate.Advancements;
using ArcCreate.Processing;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcCreate.Machines;

public sealed class MixerBlockEntity : BasinMachineBlockEntity
{
    private const string RunningTag = "Running";
    private const string TicksTag = "Ticks";
    private const int Lowered = 20;
    private const int Cycle = 40;
    private const int FastFrom = 15;
    private const int NotStarted = -1;
    private const float FullSpeed = 512.0f;
    private const float NormalDuration = 100.0f;
    private const float TicksPerStage = 15.0f;
    private const float RestingOffset = 7.0f / 16.0f;
    private const float SpillRadius = 0.25f;
    private const float SpillTurn = 25.0f * MathF.PI / 180.0f;
    private const float SpillLift = 0.25f;
    private const float SpillScatter = 1.0f / 128.0f;
    private const double SpillDepth = 1.25;
    private const float MixVolume = 0.09375f;
    private const float MixPitch = 0.5f;
    private const float SoundRange = 16.0f;
    private const float BriskSpeed = 65.0f;

    private bool _running;
    private int _ticks;
    private int _left = NotStarted;

    internal float HeadSpeed
    {
        get
        {
            if (!_running)
                return Speed / 2.0f;
            return _ticks is >= FastFrom and <= Lowered ? Speed * 2.0f : Speed;
        }
    }

    protected override RecipeBook Recipes => ProcessingRecipes.Mixing;
    protected override bool IsRunning => _running;
    protected override float MinimumSpeed => KineticSettings.MediumSpeed.Value;

    public override ulong GetType() => CreateMod.MixerType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new MixerBlockEntity();
        Clone(copy);
        return copy;
    }

    internal float GetHeadOffset(float partialTicks)
    {
        if (!_running)
            return RestingOffset;
        if (_ticks == Lowered)
            return 1.0f + RestingOffset;
        float moved = _ticks < Lowered ? _ticks + partialTicks : Cycle - _ticks - partialTicks;
        return (1.0f - MathF.Cos(moved / Lowered * MathF.PI)) / 2.0f + RestingOffset;
    }

    protected override void StartBasin()
    {
        _running = true;
        _ticks = 0;
    }

    protected override void StopBasin()
    {
        _running = false;
        _ticks = 0;
        _left = NotStarted;
    }

    protected override void TickClient()
    {
        if (_running && _ticks <= Lowered && Basin is { } basin)
        {
            basin.Stirred = true;
            if (_ticks == Lowered)
                Spill(basin.Inventory);
        }

        if (_running && _ticks == Lowered && (Math.Abs(Speed) >= BriskSpeed || Level.GetGameTime() % 2 != 0))
            PlayMixing();
        Advance();
    }

    protected override void Work()
    {
        if (_running && _ticks == Lowered && CanWork)
            Mix();
        Advance();
    }

    private void Advance()
    {
        if (!_running)
            return;
        if (!CanWork && _ticks <= Lowered)
            _ticks = Cycle - _ticks;
        if (_ticks != Lowered || !CanWork)
            _ticks++;
        if (_ticks <= Cycle)
            return;
        StopBasin();
        ScheduleCheck();
    }

    private void Mix()
    {
        if (_left < 0)
        {
            float stages = CurrentRecipe is { Duration: > 0 } ? CurrentRecipe.Duration / NormalDuration : 1.0f;
            int speedStages = Mth.Log2((int)(FullSpeed / Math.Abs(Speed)));
            _left = Math.Max(speedStages * (int)MathF.Ceiling(stages * TicksPerStage) + 1, 1);
            return;
        }

        if (--_left > 0)
            return;
        _left = NotStarted;
        bool isMade = MakeRecipe();
        if (isMade)
            AndesiteAdvancements.Mixer.AwardTo(this);
        if (!isMade || !CanRepeat())
            _ticks++;
        RequestSync();
    }

    private void PlayMixing()
    {
        PlayMixing(SoundType.GildedBlackstone);
        PlayMixing(SoundType.Netherrack);
    }

    private void PlayMixing(SoundType material)
    {
        Level.PlayLocalSound(Pos.X + 0.5, Pos.Y + 0.5, Pos.Z + 0.5, material.BreakSound, SoundSource.Blocks,
            MixVolume, MixPitch, true, SoundRange);
    }

    private void Spill(MachineInventory items)
    {
        for (uint slot = 0; slot < items.GetContainerSize(); slot++)
            if (!items.GetItem(slot).IsEmpty())
                Spill(items.GetItem(slot));
    }

    private void Spill(ItemInstance stack)
    {
        float angle = Level.Random.NextFloat() * MathF.Tau;
        float next = angle + (Speed > 0.0f ? SpillTurn : -SpillTurn);
        float x = MathF.Sin(angle) * SpillRadius;
        float z = MathF.Cos(angle) * SpillRadius;
        ItemCrumbs.Throw(Level, stack, new Vec3(Pos.X + 0.5 + x, Pos.Y - SpillDepth, Pos.Z + 0.5 + z),
            new Vec3(MathF.Sin(next) * SpillRadius - x + ItemCrumbs.Scatter(Level, SpillScatter),
                SpillLift + ItemCrumbs.Scatter(Level, SpillScatter),
                MathF.Cos(next) * SpillRadius - z + ItemCrumbs.Scatter(Level, SpillScatter)));
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        ReadProgress(tag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        base.ToClientTag(tag);
        WriteProgress(tag);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        ReadProgress(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        WriteProgress(tag);
        return tag;
    }

    private void ReadProgress(CompoundTag tag)
    {
        _running = tag.GetBoolean(RunningTag);
        _ticks = tag.GetInt(TicksTag);
    }

    private void WriteProgress(CompoundTag tag)
    {
        tag.PutBoolean(RunningTag, _running);
        tag.PutInt(TicksTag, _ticks);
    }
}
