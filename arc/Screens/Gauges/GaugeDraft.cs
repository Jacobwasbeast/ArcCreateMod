using System;
using System.Collections.Generic;
using ArcCreate.Packages.Orders;
using ArcCreate.Stock.Gauges;
using ConsolesForever.Items;

namespace ArcCreate.Screens.Gauges;

internal sealed class GaugeDraft
{
    private readonly GaugePanel _panel;
    private readonly Dictionary<GaugePlace, int> _amounts = new();
    private readonly List<GaugePlace> _known = new();
    private GaugeRecipe _recipe;

    internal GaugeDraft(GaugePanel panel)
    {
        _panel = panel;
        Settings = panel.Settings.Copy();
        Refresh();
        IsCrafting &= Settings.Pattern.Count > 0;
    }

    internal GaugeSettings Settings { get; }
    internal bool IsCrafting { get; private set; }
    internal bool HasRecipe => _recipe != null;
    internal bool IsChanged { get; private set; }
    internal IReadOnlyList<CountedItem> Pattern => _recipe.Pattern;

    internal void Refresh()
    {
        if (_known.Count == _panel.Inputs.Count && IsKnown())
            return;
        _known.Clear();
        var items = new List<ItemInstance>(_panel.Inputs.Count);
        foreach (GaugeWire input in _panel.Inputs)
        {
            _known.Add(input.From);
            items.Add(GetItem(input));
        }

        _recipe = GaugeRecipe.Find(_panel.Item, items);
        IsCrafting = _recipe != null && Settings.Pattern.Count > 0;
        if (IsCrafting)
            FollowRecipe();
        else
            Settings.Pattern = Array.Empty<CountedItem>();
    }

    internal ItemInstance GetItem(GaugeWire input)
    {
        return GaugePanel.Find(_panel.Level, input.From)?.Item ?? ItemInstance.Empty;
    }

    internal int GetAmount(GaugeWire input)
    {
        if (IsCrafting)
            return _recipe.Count(GetItem(input));
        return _amounts.TryGetValue(input.From, out int amount) ? amount : input.Amount;
    }

    internal bool ChangeAmount(GaugeWire input, int step)
    {
        ItemInstance item = GetItem(input);
        int old = GetAmount(input);
        int amount = item.IsEmpty() ? old : Math.Clamp(old + step, 1, item.GetMaxStackSize());
        _amounts[input.From] = amount;
        return Note(amount != old);
    }

    internal bool ChangeOutput(int step)
    {
        int output = Math.Clamp(Settings.Output + step, 1, _panel.Item.GetMaxStackSize());
        bool isNew = output != Settings.Output;
        Settings.Output = output;
        return Note(isNew);
    }

    internal bool SetTarget(int target)
    {
        target = Math.Clamp(target, 0, GaugeSettings.HighestTarget);
        bool isNew = target != Settings.Target;
        Settings.Target = target;
        return Note(isNew);
    }

    internal bool SetExpiry(int expiry)
    {
        expiry = Math.Clamp(expiry, GaugeSettings.Never, GaugeSettings.LongestWait);
        bool isNew = expiry != Settings.Expiry;
        Settings.Expiry = expiry;
        return Note(isNew);
    }

    internal void SwitchUnit()
    {
        Settings.IsByStack = !Settings.IsByStack;
        IsChanged = true;
    }

    internal void SetAddress(string address)
    {
        Settings.Address = address;
        IsChanged = true;
    }

    internal void SwitchCrafting()
    {
        IsCrafting = !IsCrafting;
        IsChanged = true;
        if (IsCrafting)
            FollowRecipe();
        else
            Settings.Pattern = Array.Empty<CountedItem>();
    }

    internal void Forget() => IsChanged = false;

    private void FollowRecipe()
    {
        Settings.Pattern = _recipe.Pattern;
        Settings.Output = _recipe.Output;
    }

    private bool Note(bool isNew)
    {
        IsChanged |= isNew;
        return isNew;
    }

    private bool IsKnown()
    {
        for (int i = 0; i < _known.Count; i++)
            if (_known[i] != _panel.Inputs[i].From)
                return false;
        return true;
    }
}
