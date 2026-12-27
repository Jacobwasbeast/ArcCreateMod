using System;
using System.Collections.Generic;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Packs;
using ConsolesForever.Util.Io;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Processing;

public sealed class ProcessingResult
{
    private readonly ItemInstance _stack;
    private readonly float _chance;

    internal ProcessingResult(ItemInstance stack, float chance)
    {
        _stack = stack;
        _chance = chance;
    }

    internal ItemInstance Largest => _stack;

    internal static ProcessingResult Read(JsonValue json)
    {
        string name = JavaData.JsonString(json, "id");
        Item item = JavaRecipes.ItemNamed(name);
        if (item == null || item == Items.Air)
            throw new FormatException("Unknown result item " + name);
        int count = (int)JavaData.JsonNumber(json, "count", 1.0);
        if (count < 1 || count > item.GetMaxStackSize())
            throw new FormatException("Invalid count " + count + " for " + name);
        return new ProcessingResult(new ItemInstance(item, count), (float)JavaData.JsonNumber(json, "chance", 1.0));
    }

    internal static ItemInstance PickOne(IReadOnlyList<ProcessingResult> results, Random random)
    {
        float total = 0.0f;
        foreach (ProcessingResult result in results)
            total += result._chance;
        float left = random.NextFloat() * total;
        foreach (ProcessingResult result in results)
        {
            left -= result._chance;
            if (left < 0.0f)
                return result._stack.Copy();
        }

        return ItemInstance.Empty;
    }

    internal ItemInstance Roll(Random random)
    {
        ItemInstance rolled = _stack.Copy();
        if (_chance >= 1.0f)
            return rolled;
        int count = 0;
        for (int i = 0; i < _stack.GetCount(); i++)
            if (random.NextFloat() <= _chance)
                count++;
        rolled.SetCount(count);
        return rolled;
    }
}
