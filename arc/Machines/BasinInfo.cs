using System.Globalization;
using ArcCreate.Equipment.Goggles.Info;
using ArcCreate.Fluids;
using ConsolesForever.Items;

namespace ArcCreate.Machines;

internal static class BasinInfo
{
    internal static void Add(InfoText text, BasinBlockEntity basin)
    {
        if (basin.IsEmpty)
            return;
        text.Add().Tell("create.gui.goggles.basin_contents");
        for (uint slot = 0; slot < basin.Inventory.GetContainerSize(); slot++)
        {
            ItemInstance stack = basin.Inventory.GetItem(slot);
            if (!stack.IsEmpty())
                text.Add(1).Say(stack.GetHoverName(), InfoColour.Grey)
                    .Say(" x" + stack.GetCount().ToString(CultureInfo.InvariantCulture), InfoColour.Green);
        }

        foreach (FluidCell cell in basin.Fluids.Cells)
            if (!cell.IsEmpty)
                text.Add(1).Say(FluidInfo.GetName(cell.Resource) + " ", InfoColour.Grey)
                    .Count(FluidInfo.ToMillibuckets(cell.Amount), InfoUnits.Fluid, InfoColour.Blue);
    }
}
