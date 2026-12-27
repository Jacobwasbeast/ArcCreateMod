using System;
using System.Collections.Generic;
using ArcCreate.Logistics.Filters;
using ArcCreate.Notices;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Schedules.Settings;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Schedules.Conditions;

internal abstract class CargoCondition : WaitCondition
{
    protected const string ThresholdKeys = ConditionKeys + "threshold.";
    private const string CheckedTag = "LastChecked";
    private const string CountTag = "CurrentDisplay";
    private const int More = 0;
    private const int Less = 1;
    private const int Highest = 99999;
    private const int Usual = 10;

    private static readonly string[] s_hints = { ThresholdKeys + "place_item_2", ThresholdKeys + "place_item_3" };
    private static readonly string[] s_signs = { "> ", "< ", "= " };

    private readonly ItemSetting _item;
    private readonly ChoiceSetting _comparison;
    private readonly TypedNumberSetting _amount;

    protected CargoCondition(string name, params PartSetting[] settings)
        : this(name, new ItemSetting("Item", ThresholdKeys + "place_item"),
            new ChoiceSetting("Operator", "arccreate.schedule.train_holds", More, ThresholdKeys + "greater",
                ThresholdKeys + "less", ThresholdKeys + "equal"),
            new TypedNumberSetting("Threshold", "arccreate.schedule.amount", Highest, Usual), settings)
    {
    }

    private CargoCondition(string name, ItemSetting item, ChoiceSetting comparison, TypedNumberSetting amount,
        PartSetting[] settings) : base(name, Join(settings, item, comparison, amount))
    {
        _item = item;
        _comparison = comparison;
        _amount = amount;
    }

    internal override ItemInstance Icon => _item.Item;
    internal override string Summary => s_signs[_comparison.Index] + _amount.Print() + " " + Phrase.Of(UnitKey);
    internal override IReadOnlyList<string> Hints => s_hints;
    protected ItemFilter Filter => _item.Filter;
    protected abstract string UnitKey { get; }

    internal override bool IsMet(Train train, CompoundTag progress)
    {
        int state = train.Runner.Cargo.State;
        if (progress.Contains(CheckedTag) && progress.GetInt(CheckedTag) == state)
            return false;
        progress.PutInt(CheckedTag, state);
        long count = Count(train);
        progress.PutInt(CountTag, (int)Math.Min(count, int.MaxValue));
        return _comparison.Index switch
        {
            More => count > _amount.Value,
            Less => count < _amount.Value,
            _ => count == _amount.Value
        };
    }

    internal override string DescribeWait(Train train, CompoundTag progress)
    {
        if (!progress.Contains(CountTag))
            return string.Empty;
        int offset = _comparison.Index switch { More => 1, Less => -1, _ => 0 };
        return Phrase.Of(ThresholdKeys + "status", Phrase.Print(progress.GetInt(CountTag)),
            Phrase.Print(Math.Max(0, _amount.Value + offset)), Phrase.Of(UnitKey));
    }

    protected abstract long Count(Train train);

    private static PartSetting[] Join(PartSetting[] extra, params PartSetting[] own)
    {
        var all = new PartSetting[own.Length + extra.Length];
        own.CopyTo(all, 0);
        extra.CopyTo(all, own.Length);
        return all;
    }
}
