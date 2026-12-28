using System;
using System.Collections.Generic;
using ArcCreate.Stock.Gauges;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Ponder.Building;

internal sealed class GaugeSteps
{
    private const string PausedTag = "RedstonePowered";
    private const int Stored = 1;

    private readonly SceneBuilder _scene;
    private readonly Dictionary<GaugePlace, GaugePanel> _hidden = new();

    internal GaugeSteps(SceneBuilder scene)
    {
        _scene = scene;
    }

    internal static GaugePlace TopLeft(BlockPos pos) => new(pos, 0);

    internal static GaugePlace TopRight(BlockPos pos) => new(pos, 1);

    internal static GaugePlace BottomLeft(BlockPos pos) => new(pos, 2);

    internal static GaugePlace BottomRight(BlockPos pos) => new(pos, 3);

    internal void SetItem(GaugePlace place, ItemInstance item) => Change(place, panel => panel.SetItem(item));

    internal void Rest(GaugePlace place) => Demand(place, 0);

    internal void Satisfy(GaugePlace place) => Demand(place, Stored);

    internal void Lack(GaugePlace place) => Demand(place, Stored + 1);

    internal void Pause(GaugePlace place)
    {
        _scene.World.ModifyBlockEntityTag(place.Pos, tag =>
        {
            CompoundTag panel = tag.GetCompound(GaugeSlots.NameOf(place.Slot));
            panel.PutBoolean(PausedTag, true);
            tag.Put(GaugeSlots.NameOf(place.Slot), panel);
        });
    }

    internal void Flash(GaugePlace place)
    {
        _scene.World.ModifyShown<FactoryGaugeBlockEntity>(place.Pos, gauge => gauge.GetPanel(place.Slot)?.Bulb.Flash());
    }

    internal void Hide(GaugePlace place)
    {
        _scene.World.ModifyBlockEntity<FactoryGaugeBlockEntity>(place.Pos, gauge =>
        {
            _hidden[place] = gauge.GetPanel(place.Slot);
            gauge.Take(place.Slot);
        });
    }

    internal void Show(GaugePlace place)
    {
        _scene.World.ModifyBlockEntity<FactoryGaugeBlockEntity>(place.Pos, gauge => gauge.Put(_hidden[place]));
    }

    internal void Disconnect(GaugePlace place) => Change(place, GaugeConnections.DisconnectAll);

    internal void Connect(GaugePlace place, GaugePlace from)
    {
        Change(place, panel =>
        {
            if (GaugeLinks.Find(panel.Level, from.Pos) is { } link)
                GaugeConnections.Connect(panel, link, from);
            else if (GaugePanel.Find(panel.Level, from) is { } source)
                GaugeConnections.Connect(panel, source);
        });
    }

    internal void Bend(GaugePlace place, GaugePlace from, int bend)
    {
        Change(place, panel =>
            (GaugeWire.Find(panel.Inputs, from) ?? GaugeWire.Find(panel.Links, from.Pos))?.Bend(bend));
    }

    private void Demand(GaugePlace place, int amount)
    {
        Change(place, panel =>
        {
            panel.Settings.Target = amount;
            panel.Stock = new GaugeStock(Stored, 0, 0, amount <= Stored, amount <= Stored);
        });
    }

    private void Change(GaugePlace place, Action<GaugePanel> change)
    {
        _scene.World.ModifyBlockEntity<FactoryGaugeBlockEntity>(place.Pos, gauge =>
        {
            if (gauge.GetPanel(place.Slot) is { } panel)
                change(panel);
        });
    }
}
