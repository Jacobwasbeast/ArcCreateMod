using System.Globalization;
using ArcCreate.Redstone.Detectors;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal sealed class FluidAmountSource : LineSource
{
    internal FluidAmountSource() : base("fluid_amount")
    {
    }

    protected override string ReadLine(DisplayContext context, DisplaySpace space)
    {
        if (context.SourceEntity is not SmartObserverBlockEntity observer || observer.FindFluids() is not { } fluids)
            return null;
        fluids.Count(observer.Filter, out long amount, out _);
        return amount.ToString(CultureInfo.InvariantCulture) + " " + Translate("create.generic.unit.millibuckets");
    }
}
