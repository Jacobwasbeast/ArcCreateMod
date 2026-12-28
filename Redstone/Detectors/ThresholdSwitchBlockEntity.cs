using System;
using ArcCreate.Redstone.DisplayLinks;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Redstone.Detectors;

public sealed class ThresholdSwitchBlockEntity : DetectorBlockEntity
{
    private const string AmountTag = "CurrentAmount";
    private const string LowestTag = "CurrentMinAmount";
    private const string HighestTag = "CurrentMaxAmount";
    private const string OnTag = "Powered";
    private const string PoweredTag = "PoweredAfterDelay";
    private const string KindTag = "Kind";
    private const int DefaultOnAbove = 128;
    private const int DefaultOffBelow = 64;
    private const int CheckInterval = 10;
    private const int PowerDelay = 2;
    private const int Nothing = -1;

    private readonly StoredItems _items = new();
    private readonly StoredFluids _fluids = new();
    private int _wait;
    private bool _isOn;

    internal ThresholdSettings Settings { get; private set; } = new(DefaultOnAbove, DefaultOffBelow, false, false);
    internal ThresholdKind Kind { get; private set; }
    internal int Lowest { get; private set; }
    internal int Amount { get; private set; } = Nothing;
    internal int Highest { get; private set; }
    internal bool IsPowered { get; private set; }
    internal BlockPos Target => Pos.Relative(DetectorBlock.TargetOf(Level.GetBlockState(Pos)));
    internal string MeasureKey => (Level.GetBlockEntity(Target) as IMeasured)?.AmountKey;

    public override ulong GetType() => CreateDetectors.ThresholdType.GetGameType();

    internal void Configure(ThresholdSettings settings)
    {
        bool isTurned = settings.IsInverted != Settings.IsInverted;
        Settings = settings;
        if (isTurned)
            UpdatePower();
        else
            Update();
    }

    internal void UpdatePower()
    {
        IsPowered = Settings.IsInverted != _isOn;
        Level.UpdateNeighborsAt(Pos, Level.GetBlockState(Pos).GetBlock(), false);
        Update();
    }

    public override void Tick()
    {
        if (Level.IsClientSide || _wait-- > 0)
            return;
        _wait = CheckInterval;
        Check();
    }

    public override BlockEntity Clone()
    {
        var copy = new ThresholdSwitchBlockEntity
        {
            Settings = Settings, Kind = Kind, Lowest = Lowest, Amount = Amount, Highest = Highest,
            IsPowered = IsPowered, _isOn = _isOn
        };
        copy.Filter.Set(Filter.Item);
        Clone(copy);
        return copy;
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        Read(tag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        Write(tag);
        return base.ToClientTag(tag);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Read(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        Write(tag);
        return base.Save(tag);
    }

    protected override void OnFilterChanged()
    {
        _items.Forget();
        Check();
    }

    private void Check()
    {
        BlockState state = Level.GetBlockState(Pos);
        if (state.GetBlock() is not ThresholdSwitchBlock)
            return;
        int lastAmount = Amount;
        ThresholdKind lastKind = Kind;
        if (!Measure())
        {
            Lowest = Highest = Nothing;
            if (Amount == Nothing)
                return;
            Level.SetBlock(Pos, ThresholdSwitchBlock.SetShown(state, 0), Block.UpdateAll, false);
            Amount = Nothing;
            _isOn = false;
            Update();
            SchedulePower(state.GetBlock());
            return;
        }

        Amount = Math.Max(Lowest, Math.Min(Amount, Highest));
        bool wasOn = _isOn;
        _isOn = _isOn ? Amount > Settings.OffBelow : Amount >= Settings.OnAbove;
        bool isSwitched = wasOn != _isOn;
        Level.SetBlock(Pos, ThresholdSwitchBlock.SetShown(state, GetShown()),
            isSwitched ? Block.UpdateAll : Block.UpdateClients, false);
        if (isSwitched)
            SchedulePower(state.GetBlock());
        if (!isSwitched && lastAmount == Amount && lastKind == Kind)
            return;
        DisplayLinkBlock.Notify(Level, Pos);
        Update();
    }

    private int GetShown()
    {
        if (Amount <= 0 || Highest <= Lowest)
            return 0;
        return 1 + (int)((float)(Amount - Lowest) / (Highest - Lowest) * (ThresholdSwitchBlock.MostShown - 1));
    }

    private bool Measure()
    {
        BlockPos target = Target;
        if (Level.HasChunkAt(target) && Level.GetBlockEntity(target) is IMeasured measured)
        {
            Kind = ThresholdKind.Measured;
            Lowest = measured.LowestAmount;
            Amount = measured.Amount;
            Highest = measured.HighestAmount;
            return true;
        }

        _items.Find(Level, target);
        _fluids.Find(Level, target);
        bool hasItems = _items.Exist && ThresholdSwitchBlock.IsCounted(Level, target);
        if (!hasItems && !_fluids.Exist)
        {
            Kind = ThresholdKind.Unsupported;
            return false;
        }

        Kind = hasItems ? ThresholdKind.Items : ThresholdKind.Fluids;
        Lowest = 0;
        if (hasItems && _items.AreUnchanged && !_fluids.Exist)
            return true;
        long amount = 0;
        long room = 0;
        if (hasItems)
        {
            _items.Remember();
            _items.Count(Filter, out amount, out room);
        }

        if (_fluids.Exist)
        {
            _fluids.Count(Filter, out long fluidAmount, out long fluidRoom);
            amount += fluidAmount;
            room += fluidRoom;
        }

        Amount = (int)Math.Min(amount, int.MaxValue);
        Highest = (int)Math.Min(room, int.MaxValue);
        return true;
    }

    private void SchedulePower(Block block)
    {
        if (!Level.IsBlockToBeTickedAt(Pos, block))
            Level.AddToTickNextTick(Pos, block, PowerDelay);
    }

    private void Read(CompoundTag tag)
    {
        Settings = ThresholdSettings.Load(tag);
        Amount = tag.GetInt(AmountTag);
        Lowest = tag.GetInt(LowestTag);
        Highest = tag.GetInt(HighestTag);
        _isOn = tag.GetBoolean(OnTag);
        IsPowered = tag.GetBoolean(PoweredTag);
        Kind = (ThresholdKind)tag.GetInt(KindTag);
    }

    private void Write(CompoundTag tag)
    {
        Settings.Save(tag);
        tag.PutInt(AmountTag, Amount);
        tag.PutInt(LowestTag, Lowest);
        tag.PutInt(HighestTag, Highest);
        tag.PutBoolean(OnTag, _isOn);
        tag.PutBoolean(PoweredTag, IsPowered);
        tag.PutInt(KindTag, (int)Kind);
    }
}
