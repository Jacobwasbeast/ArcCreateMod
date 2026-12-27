using System;
using ArcCreate.Advancements;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Equipment.Backtanks;

public sealed class BacktankBlockEntity : KineticBlockEntity
{
    private const string TimerTag = "Timer";
    private const string ItemTag = "Item";
    private const int SlowestSpeedOfNote = 100;
    private const int SpeedPerAir = 20;
    private const int MostAirPerStep = 5;
    private const float LongestWait = 128.0f;
    private const float SpeedPerWait = 5.0f;
    private const int WaitOffset = 108;
    private const int MostWait = 20;
    private const int FullSignal = 15;
    private const float DrawnDistance = 0.65f;
    private const int AirDrag = 1000;
    private const int AirSpeed = 50;
    private const float FilledVolume = 0.4f;
    private const int RingStep = 10;
    private const double RingSpeed = 0.25;
    private const double RingLift = 0.1;
    private const double RingRadius = 0.25;

    private ItemInstance _item = ItemInstance.Empty;
    private int _air;
    private int _wait;

    internal int ComparatorOutput
    {
        get
        {
            int capacity = GetCapacity();
            return _air == 0 ? 0 : 1 + (int)((FullSignal - 1) * (_air / (float)capacity));
        }
    }

    public override ulong GetType() => CreateBacktanks.BacktankType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new BacktankBlockEntity();
        Clone(copy);
        return copy;
    }

    protected override void OnSpeedChanged(float before)
    {
        base.OnSpeedChanged(before);
        if (Speed != 0.0f)
            CopperAdvancements.Backtank.AwardTo(this);
    }

    internal void Fill(ItemInstance placed)
    {
        _item = placed.Copy();
        _item.SetCount(1);
        _air = AirTank.GetAir(placed);
        MarkUnsaved();
        RequestSync();
    }

    internal ItemInstance MakeItem()
    {
        ItemInstance made = _item.IsEmpty()
            ? new ItemInstance(((BacktankBlock)GetState().GetBlock()).Worn)
            : _item.Copy();
        AirTank.SetAir(made, _air);
        return made;
    }

    protected override void TickClient()
    {
        if (!TakesAir() || _air == GetCapacity())
            return;
        Random random = Level.Random;
        double x = Scatter(random);
        double y = Scatter(random);
        double z = Scatter(random);
        Level.AddParticle(CreateMod.ChuteAir, Pos.X + 0.5 + x, Pos.Y + 0.5 + y, Pos.Z + 0.5 + z, -x, -y, -z,
            new[] { AirDrag, AirSpeed });
    }

    protected override void TickServer()
    {
        base.TickServer();
        if (IsRemoved() || !TakesAir())
            return;
        int capacity = GetCapacity();
        if (_air >= capacity)
            return;
        int signal = ComparatorOutput;
        float speed = Math.Abs(Speed);
        _air = Math.Min(capacity,
            _air + Math.Clamp(((int)speed - SlowestSpeedOfNote) / SpeedPerAir, 1, MostAirPerStep));
        _wait = Math.Clamp((int)(LongestWait - speed / SpeedPerWait) - WaitOffset, 0, MostWait);
        MarkUnsaved();
        if (ComparatorOutput != signal)
            Level.UpdateNeighbourForOutputSignal(Pos, GetState().GetBlock());
        if (_air == capacity)
            RequestSync();
    }

    private static double Scatter(Random random) => (random.NextFloat() - 0.5) * 2.0 * DrawnDistance;

    private bool TakesAir()
    {
        if (Speed == 0.0f || Level.GetExtraBlockState(Pos).GetMaterial() == Material.Water)
            return false;
        if (_wait == 0)
            return true;
        _wait--;
        return false;
    }

    private int GetCapacity() => AirTank.GetCapacity(_item);

    private void ShowFilled()
    {
        EquipmentSounds.ConfirmLocally(Level, Pos, FilledVolume);
        for (int angle = 0; angle < (int)RotationClock.FullTurn; angle += RingStep)
        {
            (double sin, double cos) = Math.SinCos(angle * Math.PI / 180.0);
            double length = Math.Sqrt(RingSpeed * RingSpeed + RingLift * RingLift);
            double scale = RingRadius / length;
            Level.AddParticle(ParticleType.ParticleSpit, Pos.X + 0.5 + cos * RingSpeed * scale,
                Pos.Y + 0.5 + RingLift * scale, Pos.Z + 0.5 - sin * RingSpeed * scale, cos * RingSpeed, RingLift,
                -sin * RingSpeed, Array.Empty<int>());
        }
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        int before = _air;
        ReadTank(tag);
        if (before != 0 && before != _air && _air == GetCapacity())
            ShowFilled();
    }

    public override CompoundTag ToClientTag(CompoundTag tag) => WriteTank(base.ToClientTag(tag));

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        ReadTank(tag);
    }

    public override CompoundTag Save(CompoundTag tag) => WriteTank(base.Save(tag));

    private void ReadTank(CompoundTag tag)
    {
        _air = tag.GetInt(AirTank.AirTag);
        _wait = tag.GetInt(TimerTag);
        _item = tag.Contains(ItemTag) ? new ItemInstance(tag.GetCompound(ItemTag)) : ItemInstance.Empty;
    }

    private CompoundTag WriteTank(CompoundTag tag)
    {
        tag.PutInt(AirTank.AirTag, _air);
        tag.PutInt(TimerTag, _wait);
        if (!_item.IsEmpty())
            tag.Put(ItemTag, _item.Save(new CompoundTag()));
        return tag;
    }
}
