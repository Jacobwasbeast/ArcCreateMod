using System;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Sounds;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Decoration.Clocks;

public sealed class CuckooClockBlockEntity : KineticBlockEntity
{
    private const int ShowEvent = 1;
    private const int DayLength = 24000;
    private const int HourLength = 1000;
    private const int DayStart = 6;
    private const int HoursPerDay = 24;
    private const int HoursPerTurn = 12;
    private const int MinutesPerHour = 60;
    private const float DegreesPerHour = 30.0f;
    private const float DegreesPerMinute = 6.0f;
    private const int LostPace = 24;
    private const int PigHour = 12;
    private const int PigMinutes = 5;
    private const int CreeperHour = 18;
    private const int CreeperStart = 32;
    private const int CreeperEnd = 36;
    private const int BlastTime = 50;
    private const float BlastPower = 3.0f;
    private const float SameAsPower = -1.0f;
    private const int FuseTime = 40;
    private const int FirstChime = 1;
    private const int SecondChime = 21;
    private const float ChimeVolume = 2.0f;
    private const float FirstChimePitch = 0.5f;
    private const float SecondChimePitch = 0.793701f;
    private const int TickLength = 16;
    private const int LostTickLength = 3;
    private const float QuietVolume = 1.0f / 16.0f;
    private const float FigureVolume = 0.25f;
    private const float TickPitch = 2.0f;
    private const float TockPitch = 1.5f;
    private const float DoorPitch = 2.0f;
    private const float SoundRange = 16.0f;

    private int _showTicks;

    internal ClockShow Show { get; private set; }
    internal ClockHand HourHand { get; } = new();
    internal ClockHand MinuteHand { get; } = new();

    public override ulong GetType() => CreateClocks.ClockType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new CuckooClockBlockEntity();
        Clone(copy);
        return copy;
    }

    internal float GetShowTime(float partialTicks) => MathF.Max(_showTicks - 1 + partialTicks, 0.0f);

    public override bool TriggerEvent(int id, int param)
    {
        if (id != ShowEvent)
            return base.TriggerEvent(id, param);
        Show = ClockShow.All[param];
        _showTicks = 0;
        return true;
    }

    protected override void TickServer()
    {
        base.TickServer();
        if (IsRemoved() || Speed == 0.0f || !Level.Dimension.IsNaturalDimension())
            return;
        (int hours, int minutes) = GetTime(1);
        if (Show != null)
            AdvanceShow();
        else if (hours == PigHour && minutes < PigMinutes)
            StartShow(ClockShow.Pig);
        else if (hours == CreeperHour && minutes >= CreeperStart && minutes < CreeperEnd)
            StartShow(ClockShow.Creeper);
    }

    protected override void TickClient()
    {
        base.TickClient();
        if (Speed == 0.0f)
            return;
        bool isNatural = Level.Dimension.IsNaturalDimension();
        (int hours, int minutes) = GetTime(isNatural ? 1 : LostPace);
        HourHand.Chase(hours % HoursPerTurn * DegreesPerHour);
        MinuteHand.Chase(minutes * DegreesPerMinute);
        if (Show != null)
            PlayShow();
        else
            PlayTick(isNatural ? TickLength : LostTickLength);
    }

    private (int Hours, int Minutes) GetTime(int pace)
    {
        int time = (int)(Level.GetDayTime() * pace % DayLength);
        return ((time / HourLength + DayStart) % HoursPerDay, time % HourLength * MinutesPerHour / HourLength);
    }

    private void StartShow(ClockShow show)
    {
        var clock = (CuckooClockBlock)GetState().GetBlock();
        Level.BlockEvent(Pos, clock, ShowEvent, (clock.IsMysterious ? ClockShow.Surprise : show).Id);
    }

    private void AdvanceShow()
    {
        if (Show == ClockShow.Surprise && _showTicks + 1 == BlastTime)
        {
            BlockPos pos = Pos;
            Level.DestroyBlock(pos, false);
            Level.Explode(null, pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, BlastPower, false, true,
                false, false, false, SameAsPower);
            return;
        }

        if (_showTicks++ > ClockShow.Length)
            Show = null;
    }

    private void PlayTick(int length)
    {
        long time = Level.GetGameTime();
        if (time % length == 0)
            PlaySound(SoundEvents.NoteHat, QuietVolume, time % (length * 2) == 0 ? TickPitch : TockPitch);
    }

    private void PlayShow()
    {
        int time = _showTicks++;
        if (time == FirstChime)
            PlaySound(SoundEvents.NoteChime, ChimeVolume, FirstChimePitch);
        if (time == SecondChime)
            PlaySound(SoundEvents.NoteChime, ChimeVolume, SecondChimePitch);
        if (Show == ClockShow.Surprise)
            PlayFuse(time);
        PlayFigure(time);
        if (time > ClockShow.Length)
            Show = null;
    }

    private void PlayFuse(int time)
    {
        if (time == FuseTime)
            PlaySound(SoundEvents.TNTPrimed, 1.0f, 1.0f);
        if (time <= ClockShow.FirstPhase)
            return;
        Random random = Level.Random;
        Level.AddParticle(ParticleType.ParticleLargeSmoke, Pos.X + random.NextDouble(), Pos.Y + random.NextDouble(),
            Pos.Z + random.NextDouble(), 0.0, 0.0, 0.0, Array.Empty<int>());
    }

    private void PlayFigure(int time)
    {
        int third = Show.Step / 3;
        for (int phase = ClockShow.FirstPhase; phase <= ClockShow.LastPhase; phase += Show.Step)
        {
            if (time == phase - third)
                PlaySound(SoundEvents.ChestOpen, QuietVolume, DoorPitch);
            if (time == phase)
                PlaySound(Show.Sound, FigureVolume, Show.Pitch);
            if (time == phase + third)
                PlaySound(SoundEvents.ChestClose, QuietVolume, DoorPitch);
        }
    }

    private void PlaySound(SoundEvent sound, float volume, float pitch)
    {
        Level.PlayLocalSound(Pos.X + 0.5, Pos.Y + 0.5, Pos.Z + 0.5, sound, SoundSource.Blocks, volume, pitch, false,
            SoundRange);
    }
}
