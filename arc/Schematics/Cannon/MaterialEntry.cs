using ConsolesForever.Items;

namespace ArcCreate.Schematics.Cannon;

internal readonly record struct MaterialEntry(ItemInstance Item, string Name, int Needed, int Missing)
{
    internal bool IsReady => Missing == 0;
    internal int Shown => IsReady ? Needed : Missing;
}
