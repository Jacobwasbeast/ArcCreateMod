using ArcCreate.Notices;
using ArcCreate.Redstone.Links;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Schedules.Settings;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Schedules.Conditions;

internal sealed class LinkCondition : WaitCondition
{
    private const string LinkKeys = ConditionKeys + "redstone_link";
    private const int Off = 1;

    private readonly ItemSetting _first;
    private readonly ItemSetting _second;
    private readonly ChoiceSetting _state;

    internal LinkCondition()
        : this(new ItemSetting("First", "create.logistics.firstFrequency"),
            new ItemSetting("Second", "create.logistics.secondFrequency"),
            new ChoiceSetting("Inverted", "arccreate.schedule.frequency", 0, LinkKeys + ".powered",
                LinkKeys + ".unpowered"))
    {
    }

    private LinkCondition(ItemSetting first, ItemSetting second, ChoiceSetting state)
        : base("redstone_link", first, second, state)
    {
        _first = first;
        _second = second;
        _state = state;
    }

    internal override ItemInstance Icon => new(CreateLinks.Link);
    internal override string Summary => Phrase.Of(LinkKeys + (_state.Index == Off ? "_off" : "_on"));

    internal override bool IsMet(Train train, CompoundTag progress)
    {
        var frequencies = new FrequencyPair(new Frequency(_first.Item), new Frequency(_second.Item));
        return LinkNetworks.IsPowered(frequencies) != (_state.Index == Off);
    }
}
