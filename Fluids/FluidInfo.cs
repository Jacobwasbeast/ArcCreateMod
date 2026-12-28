using ArcCreate.Equipment.Goggles.Info;
using ArcCreate.Fluids.Potions;
using Arc.Api.Transfer;
using ConsolesForever.Util.Text;

namespace ArcCreate.Fluids;

internal static class FluidInfo
{
    private const string Prefix = "create.gui.goggles.fluid_container";

    internal static string GetName(FluidVariant fluid)
    {
        return fluid.Fluid == PotionFluid.Block
            ? PotionFluid.Bottle(fluid).GetHoverName()
            : L10N.GetString(fluid.Fluid.GetDescriptionId(-1));
    }

    internal static void Add(InfoText text, FluidCell cell)
    {
        text.Add().Tell(Prefix);
        if (cell.IsEmpty)
        {
            text.Add(1).Tell(Prefix + ".capacity", InfoColour.Grey)
                .Count(ToMillibuckets(cell.Capacity), InfoUnits.Fluid, InfoColour.Gold);
            return;
        }

        text.Add(1).Say(GetName(cell.Resource), InfoColour.Grey);
        text.Add(1).Count(ToMillibuckets(cell.Amount), InfoUnits.Fluid, InfoColour.Gold)
            .Say(" / ", InfoColour.Grey)
            .Count(ToMillibuckets(cell.Capacity), InfoUnits.Fluid, InfoColour.DarkGrey);
    }

    internal static long ToMillibuckets(long amount) => amount / FluidUnits.Smallest;
}
