using System;
using System.Collections.Generic;
using ArcCreate.Advancements;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Fluids.Spouts;

internal sealed class FilledFoods
{
    private const string FoodsTag = "FilledFoods";

    private static readonly Item[] s_foods =
    {
        AdvancementPage.FindItem("create:chocolate_glazed_berries"), AdvancementPage.FindItem("create:honeyed_apple"),
        AdvancementPage.FindItem("create:sweet_roll")
    };

    private int _filled;

    internal void Add(SpoutBlockEntity spout, List<ItemInstance> results)
    {
        foreach (ItemInstance result in results)
            if (Array.IndexOf(s_foods, result.GetItem()) is var food && food >= 0)
                _filled |= 1 << food;
        if (_filled == (1 << s_foods.Length) - 1)
            CopperAdvancements.Foods.AwardTo(spout);
    }

    internal void Load(CompoundTag tag) => _filled = tag.GetByte(FoodsTag);

    internal void Save(CompoundTag tag) => tag.PutByte(FoodsTag, (byte)_filled);
}
