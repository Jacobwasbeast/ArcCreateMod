using Arc.Api.BlockEntities;
using Arc.Api.Util;
using System;
using ArcCreate.Stock.Tickers;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcCreate.Burners;

public sealed class BurnerBlockEntity : BlockEntity, ITickable, IBlockEntityClientSerializable
{
    private const string FuelTag = "fuelLevel";
    private const string TimeTag = "burnTimeRemaining";
    private const string CreativeTag = "isCreative";
    private const string GogglesTag = "Goggles";
    private const int KeeperCheckTicks = 10;
    private const int MaxTicks = 10000;
    private const int InsertBelow = 500;
    private const int FadingBelow = MaxTicks / 80;
    private const float SoundRange = 16.0f;

    private readonly BurnerHead _head = new();
    private BurnerFuel _fuel;
    private int _ticksLeft;
    private bool _isCreative;
    private int _keeperCheck;

    internal HeatLevel Heat => BurnerBlock.HeatOf(State);
    internal bool IsHeating => Heat.IsAtLeast(HeatLevel.Fading) && Level.GetBlockEntity(Pos.Above()) is IHeatUser;
    internal HeatLevel ShownHeat => Heat == HeatLevel.Smouldering && IsKeeper ? HeatLevel.Fading : Heat;
    internal BurnerHead Head => _head;
    internal bool HasGoggles { get; private set; }
    internal bool IsKeeper { get; private set; }

    private BlockState State => Level.GetBlockState(Pos);

    public override ulong GetType() => CreateMod.BurnerType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new BurnerBlockEntity { _fuel = _fuel, _ticksLeft = _ticksLeft, _isCreative = _isCreative,
            HasGoggles = HasGoggles };
        Clone(copy);
        return copy;
    }

    public override void Tick()
    {
        HeatLevel heat = Heat;
        if (heat == HeatLevel.None)
            return;
        if (Level.IsClientSide)
        {
            if (--_keeperCheck < 0)
            {
                _keeperCheck = KeeperCheckTicks;
                IsKeeper = StockKeepers.FindTicker(Level, Pos) != null;
            }

            _head.Tick(Level, Pos, State.GetValue(BurnerBlock.Facing), IsHeating);
            BurnerFlames.Smoulder(Level, Pos, heat);
            return;
        }

        if (!_isCreative && _fuel != BurnerFuel.None)
            Burn();
    }

    internal bool NeedsFuel(ItemInstance stack)
    {
        BurnerFuel fuel = BurnerFuels.Find(stack, out _);
        return Heat != HeatLevel.None && !_isCreative && fuel != BurnerFuel.None &&
               (fuel > _fuel || fuel == _fuel && _ticksLeft <= InsertBelow);
    }

    internal bool AddFuel(ItemInstance stack)
    {
        BurnerFuel fuel = BurnerFuels.Find(stack, out int ticks);
        if (_isCreative || fuel == BurnerFuel.None || fuel < _fuel)
            return false;
        if (fuel == _fuel && _ticksLeft > InsertBelow)
        {
            if (fuel == BurnerFuel.Special || _ticksLeft >= MaxTicks)
                return false;
            ticks = Math.Min(_ticksLeft + ticks, MaxTicks);
        }
        else if (fuel == _fuel)
        {
            ticks += _ticksLeft;
        }

        if (Level.IsClientSide)
        {
            BurnerFlames.Burst(Level, Pos, fuel == BurnerFuel.Special);
            return true;
        }

        _fuel = fuel;
        _ticksLeft = ticks;
        HeatLevel before = Heat;
        PlaySound(SoundEvents.BlazeShoot, 0.75f);
        UpdateHeat();
        if (before != Heat)
            PlaySound(SoundEvents.BlazeAmbient, 1.15f);
        Level.BlockEntityChanged(Pos, this);
        return true;
    }

    internal bool Wear(bool hasGoggles)
    {
        if (HasGoggles == hasGoggles)
            return false;
        HasGoggles = hasGoggles;
        if (!Level.IsClientSide)
        {
            Level.BlockEntityChanged(Pos, this);
            this.Sync();
        }

        return true;
    }

    internal void CycleHeat()
    {
        HeatLevel next = Heat == HeatLevel.Kindled ? HeatLevel.Seething
            : Heat == HeatLevel.Seething ? HeatLevel.Smouldering
            : HeatLevel.Kindled;
        if (Level.IsClientSide)
        {
            BurnerFlames.Burst(Level, Pos, next == HeatLevel.Seething);
            return;
        }

        _fuel = BurnerFuel.None;
        _ticksLeft = 0;
        _isCreative = true;
        PlaySound(SoundEvents.BlazeShoot, 0.75f);
        SetHeat(next);
        Level.BlockEntityChanged(Pos, this);
    }

    private void Burn()
    {
        if (--_ticksLeft <= 0)
        {
            bool wasSpecial = _fuel == BurnerFuel.Special;
            _fuel = wasSpecial ? BurnerFuel.Normal : BurnerFuel.None;
            _ticksLeft = wasSpecial ? MaxTicks / 2 : 0;
        }

        UpdateHeat();
        Level.BlockEntityChanged(Pos, this);
    }

    private void UpdateHeat()
    {
        SetHeat(_fuel switch
        {
            BurnerFuel.Special => HeatLevel.Seething,
            BurnerFuel.Normal => _ticksLeft < FadingBelow ? HeatLevel.Fading : HeatLevel.Kindled,
            _ => HeatLevel.Smouldering
        });
    }

    private void SetHeat(HeatLevel heat)
    {
        BlockState state = State;
        if (BurnerBlock.HeatOf(state) == heat)
            return;
        Level.SetBlock(Pos, state.SetValue(BurnerBlock.Heat, heat), Block.UpdateAll, false);
        Level.UpdateNeighbourForOutputSignal(Pos, state.GetBlock());
        BurnerBlock.TellUser(Level, Pos);
    }

    private void PlaySound(SoundEvent sound, float pitch)
    {
        Level.PlaySound(null, Pos, sound, SoundSource.Blocks, 0.125f + Level.Random.NextFloat() * 0.125f,
            pitch - Level.Random.NextFloat() * 0.25f, SoundRange);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _fuel = (BurnerFuel)Mth.Clamp(tag.GetInt(FuelTag), (int)BurnerFuel.None, (int)BurnerFuel.Special);
        _ticksLeft = tag.GetInt(TimeTag);
        _isCreative = tag.GetBoolean(CreativeTag);
        HasGoggles = tag.GetBoolean(GogglesTag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        tag.PutInt(FuelTag, (int)_fuel);
        tag.PutInt(TimeTag, _ticksLeft);
        tag.PutBoolean(CreativeTag, _isCreative);
        tag.PutBoolean(GogglesTag, HasGoggles);
        return tag;
    }

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        tag.PutBoolean(GogglesTag, HasGoggles);
        return tag;
    }

    public void FromClientTag(CompoundTag tag) => HasGoggles = tag.GetBoolean(GogglesTag);
}
