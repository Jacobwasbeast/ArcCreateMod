using System;
using ArcCreate.Settings;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Logistics.Filters;

internal sealed class FilterAmount
{
    private const string AmountTag = "FilterAmount";
    private const string UpToTag = "UpTo";
    private const int FullStack = 64;

    private static readonly NumberSides s_sides = new("create.logistics.filter.up_to",
        "create.logistics.filter.exactly");
    private static readonly NumberRange[] s_ranges = MakeRanges();

    internal NumberSetting Setting { get; } = new(GetRange(FullStack), FullStack);

    internal int Most => Math.Abs(Setting.Value);
    internal bool IsExact => Setting.Value < 0;

    internal void Fit(ItemInstance filter)
    {
        Setting.Resize(GetRange(filter.IsEmpty() ? FullStack : filter.GetMaxStackSize()));
    }

    internal void Load(CompoundTag tag, ItemInstance filter)
    {
        if (!tag.Contains(AmountTag))
            return;
        Fit(filter);
        int most = tag.GetInt(AmountTag);
        Setting.Set(tag.GetBoolean(UpToTag) ? most : -most);
    }

    internal void Save(CompoundTag tag)
    {
        tag.PutInt(AmountTag, Most);
        tag.PutBoolean(UpToTag, !IsExact);
    }

    private static NumberRange GetRange(int most) => s_ranges[Math.Min(most, FullStack) - 1];

    private static NumberRange[] MakeRanges()
    {
        var ranges = new NumberRange[FullStack];
        for (int most = 1; most <= FullStack; most++)
            ranges[most - 1] = new NumberRange("create.logistics.filter.extracted_amount",
                "create.schedule.condition.threshold.items", most)
            {
                Sides = s_sides,
                CopyKey = CopyKeys.Filter,
                Word = new NumberWord(most, "*", "create.logistics.filter.any_amount_short")
            };
        return ranges;
    }
}
