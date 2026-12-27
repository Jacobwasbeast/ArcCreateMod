using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Nbt;

namespace ArcCreate.Stock.Networks;

internal sealed class StockNetwork
{
    private const string IdTag = "Id";
    private const string PromisesTag = "Promises";
    private const string LinksTag = "Links";
    private const string PosTag = "Pos";
    private const string DimensionTag = "Dim";
    private const string OwnerTag = "Owner";
    private const string LockedTag = "Locked";
    private const int CompoundTagType = 10;

    private readonly HashSet<LinkPlace> _links = new();
    private readonly StockNetworks _networks;
    private string _owner = "";
    private bool _isLocked;

    internal StockNetwork(StockNetworks networks, long id)
    {
        _networks = networks;
        Id = id;
        Promises = new PromiseQueue(networks.SetDirty);
    }

    internal long Id { get; }
    internal PromiseQueue Promises { get; }
    internal bool IsUnused => _links.Count == 0;
    internal int LinkCount => _links.Count;

    internal bool IsLocked
    {
        get => _isLocked;
        set
        {
            _isLocked = value;
            _networks.SetDirty();
        }
    }

    internal static StockNetwork Load(StockNetworks networks, CompoundTag tag)
    {
        var network = new StockNetwork(networks, tag.GetLong(IdTag));
        network.Promises.Load(tag, PromisesTag);
        ListTag links = tag.GetList(LinksTag, CompoundTagType);
        for (int i = 0; i < links.Size(); i++)
        {
            CompoundTag link = links.GetCompound(i);
            BlockPos pos = BlockPos.DecompressBlockPos(link.GetLong(PosTag));
            network._links.Add(new LinkPlace(link.GetInt(DimensionTag), pos));
        }

        network._owner = tag.GetString(OwnerTag);
        network._isLocked = tag.GetBoolean(LockedTag);
        return network;
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutLong(IdTag, Id);
        tag.Put(PromisesTag, Promises.Save());
        var links = new ListTag();
        foreach (LinkPlace place in _links)
        {
            var link = new CompoundTag();
            link.PutLong(PosTag, place.Pos.CompressBlockPos());
            link.PutInt(DimensionTag, place.Dimension);
            links.Add(link);
        }

        tag.Put(LinksTag, links);
        tag.PutString(OwnerTag, _owner);
        tag.PutBoolean(LockedTag, _isLocked);
        return tag;
    }

    internal bool IsOwnedBy(Player player) => _owner.Length == 0 || _owner == player.GetUUID();

    internal void Add(LinkPlace link, string owner)
    {
        if (!_links.Add(link))
            return;
        if (_owner.Length == 0)
            _owner = owner;
        _networks.SetDirty();
    }

    internal void Remove(LinkPlace link)
    {
        if (_links.Remove(link))
            _networks.SetDirty();
    }
}
