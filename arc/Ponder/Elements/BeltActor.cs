using ArcCreate.Belts;

namespace ArcCreate.Ponder.Elements;

internal sealed class BeltActor
{
    internal BeltBlockEntity Belt { get; private set; }
    internal BeltItem Item { get; private set; }

    internal void Follow(BeltBlockEntity belt, BeltItem item)
    {
        Belt = belt;
        Item = item;
    }
}
