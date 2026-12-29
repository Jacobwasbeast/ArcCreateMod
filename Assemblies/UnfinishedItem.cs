using System;
using ArcCreate.Gauges;
using ConsolesForever.Items;

namespace ArcCreate.Assemblies;

internal sealed class UnfinishedItem : Item
{
    private const int StartColour = 0xFFC074;
    private const int EndColour = 0x46FFE0;

    internal UnfinishedItem()
    {
        SetMaxStackSize(1);
    }

    public override bool IsBarVisible(ItemInstance item) => true;

    public override int GetBarWidth(ItemInstance item)
    {
        return (int)MathF.Round(AssemblyPlan.GetProgress(item) * MaxBarWidth);
    }

    public override int GetBarColour(ItemInstance item)
    {
        return ColourMix.Mix(StartColour, EndColour, AssemblyPlan.GetProgress(item));
    }
}
