using System;
using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Logistics;
using ArcCreate.Packages;
using ArcCreate.Packages.Ports;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Running;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Mail;

internal sealed class StationMail
{
    private readonly Dictionary<BlockPos, MailPort> _ports = new();

    internal MailPort Attach(PostboxBlockEntity postbox)
    {
        if (!_ports.TryGetValue(postbox.Pos, out MailPort port))
        {
            port = new MailPort(postbox.Pos);
            port.Copy(postbox);
            _ports.Add(postbox.Pos, port);
            Railway.Server.MarkChanged();
        }

        port.Address = postbox.Filter;
        port.Restore(postbox);
        return port;
    }

    internal void Detach(BlockPos pos)
    {
        if (_ports.Remove(pos))
            Railway.Server.MarkChanged();
    }

    internal bool Collects(ItemInstance box)
    {
        foreach (MailPort port in _ports.Values)
            if (port.Collects(box))
                return true;
        return false;
    }

    internal bool Holds(Level level, Predicate<ItemInstance> isWanted)
    {
        foreach (MailPort port in _ports.Values)
        {
            CountedInventory boxes = port.Open(level, out _);
            for (uint slot = 0; slot < boxes.Size; slot++)
                if (boxes.GetItem(slot) is var box && port.Sends(box) && isWanted(box))
                    return true;
        }

        return false;
    }

    internal void Exchange(Train train, Level level)
    {
        if (_ports.Count == 0)
            return;
        foreach (Carriage carriage in train.Carriages)
        {
            IStorage<ItemVariant> cargo = carriage.Contraption.Storage.AllItems;
            foreach (MailPort port in _ports.Values)
                Collect(port, level, cargo);
            foreach (CountedInventory inventory in carriage.Contraption.Storage.Inventories)
                Deliver(inventory, level);
        }
    }

    internal ListTag Save()
    {
        var ports = new ListTag();
        foreach (MailPort port in _ports.Values)
            ports.Add(port.Save());
        return ports;
    }

    internal void Load(ListTag ports)
    {
        _ports.Clear();
        for (int i = 0; i < ports.Size(); i++)
        {
            MailPort port = MailPort.Load(ports.GetCompound(i));
            _ports[port.Pos] = port;
        }
    }

    private static void Collect(MailPort port, Level level, IStorage<ItemVariant> cargo)
    {
        CountedInventory boxes = port.Open(level, out PostboxBlockEntity postbox);
        for (uint slot = 0; slot < boxes.Size; slot++)
            if (port.Sends(boxes.GetItem(slot)) && Move(boxes, slot, cargo))
                port.Notice(postbox);
    }

    private static bool Move(CountedInventory from, uint slot, IStorage<ItemVariant> to)
    {
        ItemInstance box = from.GetItem(slot);
        using (Transaction transaction = Transaction.OpenOuter())
        {
            if (to.Insert(ItemVariant.Of(box), box.GetCount(), transaction) < box.GetCount())
                return false;
            transaction.Commit();
        }

        from.SetItem(slot, ItemInstance.Empty);
        return true;
    }

    private void Deliver(CountedInventory cargo, Level level)
    {
        for (uint slot = 0; slot < cargo.Size; slot++)
            if (PackageItem.IsPackage(cargo.GetItem(slot)))
                Deliver(cargo, slot, level);
    }

    private void Deliver(CountedInventory cargo, uint slot, Level level)
    {
        foreach (MailPort port in _ports.Values)
        {
            if (!port.Collects(cargo.GetItem(slot)))
                continue;
            CountedInventory boxes = port.Open(level, out PostboxBlockEntity postbox);
            if (!Move(cargo, slot, boxes.Storage))
                continue;
            port.Notice(postbox);
            return;
        }
    }
}
