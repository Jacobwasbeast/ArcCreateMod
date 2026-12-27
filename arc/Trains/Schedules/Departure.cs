using ArcCreate.Trains.Running;

namespace ArcCreate.Trains.Schedules;

internal sealed record Departure(Train Train, int Ticks, string Title, string Station)
{
    internal const int Unknown = -1;
    internal const int Imminent = 200;

    internal static int Compare(Departure first, Departure second)
    {
        int order = first.Rank.CompareTo(second.Rank);
        return order != 0 ? order : string.CompareOrdinal(first.Train.ShownName, second.Train.ShownName);
    }

    private int Rank => Ticks == Unknown ? int.MaxValue : Ticks < Imminent ? 0 : Ticks;
}
