using Arc.Api.Saving;
using ArcCreate.Trains.Signals;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Graph;

internal sealed class RailwayData : VersionedSavedData
{
    internal const string FileName = "create_tracks";

    private const string GraphsTag = "Graphs";
    private const string GroupsTag = "Groups";
    private const string TrainsTag = "Trains";

    internal RailwayData(string id) : base(id)
    {
        Railway = new Railway { Feed = new RailwayFeed(), Changed = SetDirty };
    }

    internal Railway Railway { get; }

    protected override int Version => 1;

    protected override void Read(CompoundTag tag)
    {
        ListTag groups = tag.GetList(GroupsTag, Tag.TagCompound);
        for (int i = 0; i < groups.Size(); i++)
            Railway.Add(SignalGroup.Load(Railway, groups.GetCompound(i)));
        ListTag graphs = tag.GetList(GraphsTag, Tag.TagCompound);
        for (int i = 0; i < graphs.Size(); i++)
            Railway.Add(GraphData.Load(Railway, graphs.GetCompound(i)));
        foreach (TrackGraph graph in Railway.Graphs)
            foreach (EdgePoint point in graph.Points)
                if (point is SignalBoundary signal)
                    signal.LinkGroups(Railway);
        Railway.Trains.Load(tag.GetList(TrainsTag, Tag.TagCompound));
    }

    protected override void Write(CompoundTag tag)
    {
        var groups = new ListTag();
        foreach (SignalGroup group in Railway.Groups)
            if (!group.BelongsToGraph || Railway.FindGraph(group.Id) != null)
                groups.Add(group.Save());
        tag.Put(GroupsTag, groups);
        var graphs = new ListTag();
        foreach (TrackGraph graph in Railway.Graphs)
            graphs.Add(GraphData.Save(graph));
        tag.Put(GraphsTag, graphs);
        tag.Put(TrainsTag, Railway.Trains.Save());
    }
}
