using System;
using System.Collections.Generic;
using ArcCreate.Logistics.Filters;
using ArcCreate.Packages.Orders;
using ArcCreate.Stock.Networks;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Stock.Gauges;

internal sealed class GaugePanel
{
    private const string ItemTag = "Filter";
    private const string TimerTag = "Timer";
    private const string PausedTag = "RedstonePowered";
    private const string TargetsTag = "Targeting";
    private const string InputsTag = "TargetedBy";
    private const string LinksTag = "TargetedByLinks";
    private const string PromisesTag = "Promises";
    private const int SignalInterval = 40;
    private const int IdleColour = 0x888898;
    private const int WaitingColour = 0x5B3B3B;
    private const int EnoughColour = 0x9EFF7F;
    private const int PromisedColour = 0x22AFAF;
    private const int MissingColour = 0x3D6EBD;

    private readonly GaugeMonitor _monitor;
    private bool _isAwake;

    internal GaugePanel(FactoryGaugeBlockEntity gauge, int slot, long network)
    {
        Gauge = gauge;
        Slot = slot;
        Network = network;
        _monitor = new GaugeMonitor(this);
        OwnPromises = new PromiseQueue(() => Gauge.MarkUnsaved());
    }

    internal FactoryGaugeBlockEntity Gauge { get; private set; }
    internal int Slot { get; private set; }
    internal long Network { get; private set; }
    internal ItemInstance Item { get; private set; } = ItemInstance.Empty;
    internal GaugeSettings Settings { get; private set; } = new();
    internal GaugeBulb Bulb { get; } = new();
    internal PromiseQueue OwnPromises { get; }
    internal List<GaugeWire> Inputs { get; } = new();
    internal List<GaugeWire> Links { get; } = new();
    internal List<GaugePlace> Targets { get; } = new();
    internal GaugeStock Stock { get; set; }
    internal bool IsPaused { get; private set; }
    internal int Timer { get; set; }

    internal GaugePlace Place => new(Gauge.Pos, Slot);
    internal Level Level => Gauge.Level;
    internal bool IsActive => Settings.Target > 0;
    internal int UnitSize => Settings.IsByStack ? Item.GetMaxStackSize() : 1;
    internal int Demand => Item.IsEmpty() ? 0 : Settings.Target * UnitSize;

    internal bool LacksAddress => (Inputs.Count > 0 || Gauge.IsRestocker) && IsActive &&
                                  string.IsNullOrWhiteSpace(Settings.Address);

    internal int Colour => !IsActive || LacksAddress || IsPaused ? IdleColour
        : Stock.IsWaiting ? WaitingColour
        : Stock.IsEnough ? EnoughColour
        : Stock.IsPromised ? PromisedColour
        : MissingColour;

    internal static GaugePanel Find(Level level, GaugePlace place)
    {
        return level.HasChunkAt(place.Pos) && level.GetBlockEntity(place.Pos) is FactoryGaugeBlockEntity gauge
            ? gauge.GetPanel(place.Slot)
            : null;
    }

    internal bool SetItem(ItemInstance item)
    {
        if (item.GetItem() is FilterItem)
            return false;
        Item = item.Copy();
        if (!Item.IsEmpty())
            Item.SetCount(1);
        Gauge.MarkChanged();
        return true;
    }

    internal void Configure(GaugeSettings settings)
    {
        bool isTargetNew = settings.Target != Settings.Target || settings.IsByStack != Settings.IsByStack;
        settings.Output = Math.Clamp(settings.Output, 1, Math.Max(1, Item.GetMaxStackSize()));
        Settings = settings;
        if (isTargetNew)
        {
            GaugeRequests.Hasten(this);
            GaugeConnections.NotifyLinks(this);
        }

        Gauge.MarkChanged();
    }

    internal void Reset()
    {
        ForgetPromises();
        GaugeConnections.DisconnectAll(this);
        Item = ItemInstance.Empty;
        Settings = new GaugeSettings();
        Gauge.MarkChanged();
    }

    internal void ForgetPromises()
    {
        _monitor.FindPromises()?.Clear(Item);
        GaugeRequests.Hasten(this);
    }

    internal void ForgetConnections()
    {
        Inputs.Clear();
        Links.Clear();
        Targets.Clear();
        Settings.Expiry = GaugeSettings.Never;
        Settings.Output = 1;
        Settings.Pattern = Array.Empty<CountedItem>();
    }

    internal void MoveTo(FactoryGaugeBlockEntity gauge, int slot)
    {
        Gauge = gauge;
        Slot = slot;
    }

    internal void Tick(int age)
    {
        if (!_isAwake)
        {
            _isAwake = true;
            GaugeConnections.NotifyLinks(this);
        }

        if (age % SignalInterval == 0)
            CheckSignals();
        _monitor.Tick(age);
        GaugeRequests.Tick(this);
    }

    internal void CheckSignals()
    {
        bool isPaused = false;
        foreach (GaugeWire wire in Links)
        {
            if (GaugeLinks.Find(Level, wire.From.Pos) is not { } link)
                return;
            isPaused |= link.PausesGauges;
        }

        if (isPaused == IsPaused)
            return;
        IsPaused = isPaused;
        Timer = 1;
        Gauge.MarkChanged();
    }

    internal void Load(CompoundTag tag)
    {
        Network = tag.GetLong(NetworkTag.Name);
        Item = tag.Contains(ItemTag) ? new ItemInstance(tag.GetCompound(ItemTag)) : ItemInstance.Empty;
        Settings = GaugeSettings.Load(tag);
        Stock = GaugeStock.Load(tag);
        Timer = tag.GetInt(TimerTag);
        IsPaused = tag.GetBoolean(PausedTag);
        GaugePlace.LoadAll(tag, TargetsTag, Targets);
        GaugeWire.LoadAll(tag, InputsTag, Inputs);
        GaugeWire.LoadAll(tag, LinksTag, Links);
        if (tag.Contains(PromisesTag))
            OwnPromises.Load(tag, PromisesTag);
    }

    internal CompoundTag Save(bool isForClient)
    {
        var tag = new CompoundTag();
        tag.PutLong(NetworkTag.Name, Network);
        if (!Item.IsEmpty())
            tag.Put(ItemTag, Item.Save(new CompoundTag()));
        Settings.Save(tag);
        Stock.Save(tag);
        tag.PutInt(TimerTag, Timer);
        tag.PutBoolean(PausedTag, IsPaused);
        tag.Put(TargetsTag, GaugePlace.SaveAll(Targets));
        tag.Put(InputsTag, GaugeWire.SaveAll(Inputs));
        tag.Put(LinksTag, GaugeWire.SaveAll(Links));
        if (!isForClient && !OwnPromises.IsEmpty)
            tag.Put(PromisesTag, OwnPromises.Save());
        return tag;
    }
}
