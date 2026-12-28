using ArcCreate.Decoration.Seats;
using ArcCreate.Notices;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Schedules.Settings;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Schedules.Conditions;

internal sealed class PassengerCondition : WaitCondition
{
    private const string PlayerKeys = ConditionKeys + "player_count.";
    private const int Most = 20;
    private const int OrMore = 1;

    private readonly NumberSetting _players;
    private readonly ChoiceSetting _comparison;

    internal PassengerCondition()
        : this(new NumberSetting("Count", PlayerKeys + "players", 0, Most, 0),
            new ChoiceSetting("Exact", PlayerKeys + "condition", 0, PlayerKeys + "exactly", PlayerKeys + "or_above"))
    {
    }

    private PassengerCondition(NumberSetting players, ChoiceSetting comparison)
        : base("player_count", players, comparison)
    {
        _players = players;
        _comparison = comparison;
    }

    internal override ItemInstance Icon => new(CreateSeats.Seats[DyeColor.Yellow.BlockData]);
    internal override string Summary =>
        Phrase.Of(PlayerKeys + (_players.Value == 1 ? "summary" : "summary_plural"), _players.Print());

    internal override bool IsMet(Train train, CompoundTag progress)
    {
        int seated = train.CountPlayers();
        return _comparison.Index == OrMore ? seated >= _players.Value : seated == _players.Value;
    }

    internal override string DescribeWait(Train train, CompoundTag progress)
    {
        return Phrase.Of(PlayerKeys + "status", Phrase.Print(train.CountPlayers()), _players.Print());
    }
}
