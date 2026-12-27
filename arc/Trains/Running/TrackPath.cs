using System.Collections.Generic;
using ArcCreate.Trains.Graph;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Running;

internal sealed class TrackPath
{
    private readonly IReadOnlyList<EdgeEnds> _turns;

    internal TrackPath(IReadOnlyList<EdgeEnds> turns)
    {
        _turns = turns;
    }

    internal static TrackPath Empty { get; } = new(new List<EdgeEnds>());

    internal TrackEdge Choose(List<TrackEdge> choices, ref int turnsTaken)
    {
        if (turnsTaken >= _turns.Count)
            return choices[0];
        EdgeEnds wanted = _turns[turnsTaken];
        foreach (TrackEdge choice in choices)
        {
            if (choice.Ends != wanted)
                continue;
            turnsTaken++;
            return choice;
        }

        return choices[0];
    }

    internal ListTag Save(int turnsTaken)
    {
        var list = new ListTag();
        for (int i = turnsTaken; i < _turns.Count; i++)
        {
            var turn = new CompoundTag();
            _turns[i].Save(turn);
            list.Add(turn);
        }

        return list;
    }

    internal static TrackPath Load(ListTag list)
    {
        var turns = new List<EdgeEnds>();
        for (int i = 0; i < list.Size(); i++)
            turns.Add(EdgeEnds.Load(list.GetCompound(i)));
        return new TrackPath(turns);
    }
}
