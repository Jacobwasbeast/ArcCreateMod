using System;
using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcCreate.Belts;
using ArcCreate.Fans;
using ArcCreate.Fans.Treatments;
using ArcCreate.Worlds;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Logistics.Depots;

public sealed class DepotBlockEntity : BlockEntity, IBlockEntityClientSerializable, ITickable, IDepot
{
    private readonly DepotItems _items;

    public DepotBlockEntity()
    {
        _items = new DepotItems(this);
    }

    DepotItems IDepot.Items => _items;

    public bool CarriesFunnels => true;

    public override ulong GetType() => CreateMod.DepotType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new DepotBlockEntity();
        Clone(copy);
        return copy;
    }

    public bool AcceptsFrom(Direction movement) => true;

    public bool CanReceive(Direction movement) => _items.CanReceive;

    public int CountRoom(ItemInstance stack, Direction movement) => _items.CountRoom(stack);

    bool IItemCarrier.HasCentred(float reach, Predicate<ItemInstance> accepts) => _items.HasCentred(reach, accepts);

    public void Receive(BeltItem item, Direction movement) => _items.Receive(item, movement);

    ItemInstance IItemCarrier.TakeCentred(Predicate<ItemInstance> accepts) => _items.TakeCentred(accepts);

    bool IAirTarget.Treat(AirTreatment treatment) => _items.Treat(treatment);

    public override void Tick()
    {
        _items.Tick();
        if (!Level.IsClientSide)
            _items.Flush();
    }

    public void FromClientTag(CompoundTag tag) => _items.Load(tag);

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        _items.Save(tag);
        return ClientTag.Fit(tag);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _items.Load(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        _items.Save(tag);
        return tag;
    }
}
