using System;
using ConsolesForever.Items;

namespace ArcCreate.Assemblies;

internal sealed class UnfinishedItem : Item, IBarredItem
{
    private const int StartColour = 0xFFC074;
    private const int EndColour = 0x46FFE0;
    private const int ByteMask = 0xFF;
    private const int RedShift = 16;
    private const int GreenShift = 8;

    internal UnfinishedItem()
    {
        SetMaxStackSize(1);
    }

    public float GetBarFill(ItemInstance stack) => AssemblyPlan.GetProgress(stack);

    public int GetBarColour(ItemInstance stack)
    {
        float progress = AssemblyPlan.GetProgress(stack);
        return Mix(progress, RedShift) | Mix(progress, GreenShift) | Mix(progress, 0);
    }

    private static int Mix(float progress, int shift)
    {
        int start = StartColour >> shift & ByteMask;
        int end = EndColour >> shift & ByteMask;
        return (int)MathF.Round(start + (end - start) * progress) << shift;
    }
}
