using System.Collections.Generic;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Stock.Gauges;

internal sealed class GaugeLinks
{
    private const string Name = "LinkedGauges";

    private readonly BlockEntity _entity;
    private readonly IGaugeLink _link;
    private readonly List<GaugePlace> _places = new();
    private bool _isChanged;

    internal GaugeLinks(BlockEntity entity, IGaugeLink link)
    {
        _entity = entity;
        _link = link;
    }

    internal IReadOnlyList<GaugePlace> Places => _places;

    internal static IGaugeLink Find(Level level, BlockPos pos)
    {
        return level.HasChunkAt(pos) ? level.GetBlockEntity(pos) as IGaugeLink : null;
    }

    internal void Add(GaugePlace place)
    {
        if (_places.Contains(place))
            return;
        _places.Add(place);
        _isChanged = true;
    }

    internal void Remove(GaugePlace place) => _isChanged |= _places.Remove(place);

    internal bool? IsAnySatisfied()
    {
        for (int i = _places.Count - 1; i >= 0; i--)
        {
            if (!_entity.Level.HasChunkAt(_places[i].Pos))
                return null;
            if (FindPanel(i) is { IsActive: true, Stock.IsEnough: true })
                return true;
        }

        return false;
    }

    internal void NotifyPanels()
    {
        for (int i = _places.Count - 1; i >= 0; i--)
            if (_entity.Level.HasChunkAt(_places[i].Pos))
                FindPanel(i)?.CheckSignals();
    }

    internal void DisconnectAll()
    {
        foreach (GaugePlace place in _places)
            if (GaugePanel.Find(_entity.Level, place) is { } panel &&
                GaugeWire.Find(panel.Links, _entity.Pos) is { } wire)
            {
                panel.Links.Remove(wire);
                panel.Gauge.MarkChanged();
            }

        _places.Clear();
    }

    internal void Tick()
    {
        if (!_isChanged)
            return;
        _isChanged = false;
        if (!_link.FeedsGauges)
            _link.OnGaugesChanged();
        _entity.Level.BlockEntityChanged(_entity.Pos, _entity);
    }

    internal void Load(CompoundTag tag) => GaugePlace.LoadAll(tag, Name, _places);

    internal void Save(CompoundTag tag)
    {
        if (_places.Count > 0)
            tag.Put(Name, GaugePlace.SaveAll(_places));
    }

    private GaugePanel FindPanel(int index)
    {
        if (GaugePanel.Find(_entity.Level, _places[index]) is { } panel &&
            GaugeWire.Find(panel.Links, _entity.Pos) != null)
            return panel;
        _places.RemoveAt(index);
        _isChanged = true;
        return null;
    }
}
