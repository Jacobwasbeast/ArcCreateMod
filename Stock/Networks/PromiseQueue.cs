using System;
using System.Collections.Generic;
using ArcCreate.Packages.Orders;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Stock.Networks;

internal sealed class PromiseQueue
{
    internal const int Forever = -1;
    private const int CompoundTagType = 10;

    private readonly List<Promise> _promises = new();
    private readonly Action _onChanged;

    internal PromiseQueue(Action onChanged)
    {
        _onChanged = onChanged;
    }

    internal bool IsEmpty => _promises.Count == 0;

    internal void Add(ItemInstance stack, int count)
    {
        ItemInstance one = stack.Copy();
        one.SetCount(1);
        _promises.Add(new Promise(new CountedItem(one, count)));
        _onChanged();
    }

    internal int CountPromised(ItemInstance stack, int longest)
    {
        int promised = 0;
        for (int i = _promises.Count - 1; i >= 0; i--)
        {
            Promise promise = _promises[i];
            if (!promise.Item.Is(stack))
                continue;
            if (longest == Forever || promise.Age < longest)
                promised += promise.Item.Count;
            else
                RemoveAt(i);
        }

        return promised;
    }

    internal void Clear(ItemInstance stack)
    {
        for (int i = _promises.Count - 1; i >= 0; i--)
            if (_promises[i].Item.Is(stack))
                RemoveAt(i);
    }

    internal void OnArrived(ItemInstance stack, int count)
    {
        for (int i = 0; i < _promises.Count && count > 0; i++)
        {
            CountedItem promised = _promises[i].Item;
            if (!promised.Is(stack))
                continue;
            int kept = Math.Min(count, promised.Count);
            count -= kept;
            promised.Count -= kept;
            _onChanged();
            if (promised.Count <= 0)
                RemoveAt(i--);
        }
    }

    internal void Tick()
    {
        if (IsEmpty)
            return;
        foreach (Promise promise in _promises)
            promise.Tick();
        _onChanged();
    }

    internal ListTag Save()
    {
        var list = new ListTag();
        foreach (Promise promise in _promises)
            list.Add(promise.Save());
        return list;
    }

    internal void Load(CompoundTag tag, string name)
    {
        _promises.Clear();
        ListTag list = tag.GetList(name, CompoundTagType);
        for (int i = 0; i < list.Size(); i++)
            _promises.Add(Promise.Load(list.GetCompound(i)));
    }

    private void RemoveAt(int index)
    {
        _promises.RemoveAt(index);
        _onChanged();
    }
}
