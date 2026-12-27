using ArcCreate.Gauges;
using ConsolesForever.Items;

namespace ArcCreate.Assemblies;

internal sealed class UnfinishedItem : Item, IBarredItem
{
    private const int StartColour = 0xFFC074;
    private const int EndColour = 0x46FFE0;

    internal UnfinishedItem()
    {
        SetMaxStackSize(1);
    }

    public bool HasBar(ItemInstance stack) => true;

    public float GetBarFill(ItemInstance stack) => AssemblyPlan.GetProgress(stack);

    public int GetBarColour(ItemInstance stack)
    {
        return ColourMix.Mix(StartColour, EndColour, AssemblyPlan.GetProgress(stack));
    }
}
