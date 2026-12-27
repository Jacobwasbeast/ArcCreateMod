using ConsolesForever.Items;

namespace ArcCreate.Schematics.Cannon;

internal readonly record struct MaterialEntry(ItemInstance Item, string Name, int Needed, int Missing)
{
    internal bool IsReady => Missing == 0;

    internal string Count
    {
        get
        {
            int shown = IsReady ? Needed : Missing;
            int size = Item.GetMaxStackSize();
            string count = " x" + shown;
            return size > 1 && shown > size ? count + " | " + shown / size + "x" + size + " +" + shown % size : count;
        }
    }
}
