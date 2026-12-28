using System;
using System.Collections.Generic;
using Arc.Api.Networking;
using ArcCreate.Logistics.Filters;
using ArcCreate.Packages.Orders;
using ArcCreate.Stock.Tickers;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Stock;

internal sealed class StockView
{
    internal const int Across = 9;
    private const char ModPrefix = '@';

    private readonly List<CountedItem> _arriving = new();
    private readonly List<StockGroup> _groups = new();
    private readonly HashSet<int> _hidden = new();
    private readonly List<CountedItem> _listed;
    private readonly List<CountedItem> _found = new();
    private ItemSummary _stock = new();
    private string _query = "";

    internal StockView(int[] hidden, List<CountedItem> listed)
    {
        _listed = listed;
        if (hidden != null)
            _hidden.UnionWith(hidden);
    }

    internal List<StockRow> Rows { get; } = new();
    internal int Links { get; private set; }
    internal bool HasArrived { get; private set; }
    internal bool HasChangedHidden { get; private set; }
    internal bool IsEmpty => _stock.IsEmpty;
    internal int FirstCell => Math.Max(0, Rows.FindIndex(row => !row.IsHeading)) * Across;

    internal string Query
    {
        get => _query;
        set
        {
            if (value == _query)
                return;
            _query = value;
            Search();
        }
    }

    internal bool IsList => _listed != null;
    internal IReadOnlyList<CountedItem> Found => _found;

    internal int CountOf(ItemInstance stack) => _stock.CountOf(stack);

    internal int[] GetHidden()
    {
        var hidden = new int[_hidden.Count];
        _hidden.CopyTo(hidden);
        return hidden;
    }

    internal CountedItem Find(int cell)
    {
        int row = cell / Across;
        if (row < 0 || row >= Rows.Count || Rows[row].IsHeading)
            return null;
        List<CountedItem> items = Rows[row].Group.Found;
        int index = Rows[row].First + cell % Across;
        return index < items.Count ? items[index] : null;
    }

    internal void Toggle(StockGroup group)
    {
        group.IsHidden = !group.IsHidden;
        if (group.IsHidden)
            _hidden.Add(group.Category);
        else
            _hidden.Remove(group.Category);
        HasChangedHidden = true;
        Arrange();
    }

    internal bool Read(PacketByteBuf buffer, IReadOnlyList<ItemInstance> categories)
    {
        int links = buffer.ReadVarInt();
        if (buffer.ReadBoolean())
            _arriving.Clear();
        bool isLast = buffer.ReadBoolean();
        _arriving.AddRange(CountedItem.ReadAll(buffer, TickerPackets.KindsPerPacket));
        if (!isLast)
            return false;
        Links = links;
        HasArrived = true;
        _stock = new ItemSummary();
        foreach (CountedItem item in _arriving)
            _stock.Add(item.Stack, item.Count);
        Find();
        Sort(categories);
        Search();
        return true;
    }

    private void Find()
    {
        _found.Clear();
        if (_listed == null)
        {
            _found.AddRange(_arriving);
            return;
        }

        foreach (CountedItem item in _listed)
        {
            int count = Math.Min(item.Count, _stock.CountOf(item.Stack));
            if (count > 0)
                _found.Add(new CountedItem(item.Stack, count));
        }

        if (_found.Count > PackageOrder.MostKinds)
            _found.RemoveRange(PackageOrder.MostKinds, _found.Count - PackageOrder.MostKinds);
    }

    private void Sort(IReadOnlyList<ItemInstance> categories)
    {
        _groups.Clear();
        var filters = new ItemFilter[categories.Count];
        for (int i = 0; i < categories.Count; i++)
        {
            filters[i] = new ItemFilter("");
            filters[i].Set(categories[i]);
            AddGroup(i, categories[i].GetHoverName());
        }

        AddGroup(StockGroup.Unsorted, L10N.GetString("create.gui.stock_keeper.unsorted_category"));
        foreach (CountedItem item in _found)
        {
            int group = 0;
            while (group < filters.Length && !filters[group].Accepts(item.Stack))
                group++;
            _groups[group].Items.Add(item);
        }
    }

    private void AddGroup(int category, string name)
    {
        _groups.Add(new StockGroup(category, name) { IsHidden = _hidden.Contains(category) });
    }

    private void Search()
    {
        foreach (StockGroup group in _groups)
        {
            group.Found.Clear();
            foreach (CountedItem item in group.Items)
                if (IsWanted(item.Stack))
                    group.Found.Add(item);
        }

        Arrange();
    }

    private bool IsWanted(ItemInstance stack)
    {
        if (_query.Length == 0)
            return true;
        ResourceLocation id = Item.ItemRegistry.GetKey(stack.GetItem());
        return _query[0] == ModPrefix
            ? id.NameSpace.Contains(_query[1..], StringComparison.OrdinalIgnoreCase)
            : stack.GetHoverName().Contains(_query, StringComparison.OrdinalIgnoreCase) ||
              id.Path.Contains(_query, StringComparison.OrdinalIgnoreCase);
    }

    private void Arrange()
    {
        Rows.Clear();
        bool hasHeadings = HasSortedItems();
        foreach (StockGroup group in _groups)
        {
            if (group.Found.Count == 0)
                continue;
            if (hasHeadings)
                Rows.Add(new StockRow(group, StockRow.Heading));
            if (hasHeadings && group.IsHidden)
                continue;
            for (int first = 0; first < group.Found.Count; first += Across)
                Rows.Add(new StockRow(group, first));
        }
    }

    private bool HasSortedItems()
    {
        foreach (StockGroup group in _groups)
            if (group.Category != StockGroup.Unsorted && group.Found.Count > 0)
                return true;
        return false;
    }
}
