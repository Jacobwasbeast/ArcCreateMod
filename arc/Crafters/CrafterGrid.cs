using System;
using System.Collections.Generic;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Crafters;

internal sealed class CrafterGrid
{
    private const string ColumnTag = "x";
    private const string RowTag = "y";
    private const string ItemTag = "item";

    internal CrafterGrid()
    {
    }

    internal CrafterGrid(ItemInstance stack)
    {
        Items.Add(new GridItem(0, 0, stack));
    }

    internal List<GridItem> Items { get; } = new();
    internal float MiddleX { get; private set; }
    internal float MiddleY { get; private set; }

    internal bool IsBlank
    {
        get
        {
            foreach (GridItem item in Items)
                if (!item.Stack.IsEmpty())
                    return false;
            return true;
        }
    }

    internal static CrafterGrid Load(ListTag list)
    {
        var grid = new CrafterGrid();
        for (int i = 0; i < list.Size(); i++)
        {
            CompoundTag tag = list.GetCompound(i);
            grid.Items.Add(new GridItem(tag.GetInt(ColumnTag), tag.GetInt(RowTag),
                tag.Contains(ItemTag) ? new ItemInstance(tag.GetCompound(ItemTag)) : ItemInstance.Empty));
        }

        grid.FindMiddle();
        return grid;
    }

    internal ListTag Save()
    {
        var list = new ListTag();
        foreach (GridItem item in Items)
        {
            var tag = new CompoundTag();
            tag.PutInt(ColumnTag, item.X);
            tag.PutInt(RowTag, item.Y);
            if (!item.Stack.IsEmpty())
                tag.Put(ItemTag, item.Stack.Save(new CompoundTag()));
            list.Add(tag);
        }

        return list;
    }

    internal void MoveInto(CrafterGrid other, CrafterPointing pointing)
    {
        foreach (GridItem item in Items)
            other.Put(new GridItem(item.X + pointing.OffsetX, item.Y + pointing.OffsetY, item.Stack));
    }

    internal ItemInstance GetMiddleItem()
    {
        foreach (GridItem item in Items)
            if (item.IsMiddle)
                return item.Stack;
        return ItemInstance.Empty;
    }

    private void Put(GridItem item)
    {
        Items.RemoveAll(other => other.X == item.X && other.Y == item.Y);
        Items.Add(item);
    }

    private void FindMiddle()
    {
        int minX = 0;
        int minY = 0;
        int maxX = 0;
        int maxY = 0;
        foreach (GridItem item in Items)
        {
            minX = Math.Min(minX, item.X);
            minY = Math.Min(minY, item.Y);
            maxX = Math.Max(maxX, item.X);
            maxY = Math.Max(maxY, item.Y);
        }

        MiddleX = (minX + maxX) / 2.0f;
        MiddleY = (minY + maxY) / 2.0f;
    }
}
