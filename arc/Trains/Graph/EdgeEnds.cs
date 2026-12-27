using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Graph;

internal readonly record struct EdgeEnds(TrackNodeLocation First, TrackNodeLocation Second)
{
    private const string FirstTag = "From";
    private const string SecondTag = "To";

    internal EdgeEnds Reverse() => new(Second, First);

    internal bool Joins(TrackNodeLocation first, TrackNodeLocation second)
    {
        return First == first && Second == second || First == second && Second == first;
    }

    internal void Save(CompoundTag tag)
    {
        tag.Put(FirstTag, First.Save());
        tag.Put(SecondTag, Second.Save());
    }

    internal static EdgeEnds Load(CompoundTag tag)
    {
        return new EdgeEnds(TrackNodeLocation.Load(tag.GetCompound(FirstTag)),
            TrackNodeLocation.Load(tag.GetCompound(SecondTag)));
    }
}
