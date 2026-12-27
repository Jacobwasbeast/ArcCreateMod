using ConsolesForever.Nbt;

namespace ArcCreate.Stock.Gauges;

internal readonly record struct GaugeStock(int Stored, int Promised, int MissingLinks, bool IsEnough, bool IsPromised)
{
    private const string StoredTag = "LastLevel";
    private const string PromisedTag = "LastPromised";
    private const string LinksTag = "LastUnloadedLinks";
    private const string EnoughTag = "Satisfied";
    private const string ExpectedTag = "PromisedSatisfied";

    internal bool IsWaiting => MissingLinks > 0;

    internal static GaugeStock Load(CompoundTag tag)
    {
        return new GaugeStock(tag.GetInt(StoredTag), tag.GetInt(PromisedTag), tag.GetInt(LinksTag),
            tag.GetBoolean(EnoughTag), tag.GetBoolean(ExpectedTag));
    }

    internal void Save(CompoundTag tag)
    {
        tag.PutInt(StoredTag, Stored);
        tag.PutInt(PromisedTag, Promised);
        tag.PutInt(LinksTag, MissingLinks);
        tag.PutBoolean(EnoughTag, IsEnough);
        tag.PutBoolean(ExpectedTag, IsPromised);
    }
}
