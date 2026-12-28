using Arc.Api.Transfer;
using ArcCreate.Packages;
using ArcCreate.Processing;
using ConsolesForever.Items;

namespace ArcCreate.Logistics.Filters;

internal sealed class SampleTest : FilterTest
{
    private readonly ItemInstance _sample;
    private FluidVariant _fluid;

    internal SampleTest(ItemInstance sample)
    {
        _sample = sample;
    }

    private FluidVariant Fluid => _fluid ??= EmptiedItem.Of(_sample)?.Fluid ?? FluidVariant.Blank;

    internal override bool Accepts(ItemInstance stack, bool matchesData)
    {
        if (_sample.IsEmpty())
            return true;
        if (PackageItem.IsPackage(_sample) && PackageItem.IsPackage(stack))
            return true;
        return matchesData
            ? _sample.SameItem(stack) && ItemInstance.TagMatches(_sample, stack)
            : _sample.SameItemIgnoreDurability(stack);
    }

    internal override bool Accepts(FluidVariant fluid, bool matchesData)
    {
        if (_sample.IsEmpty())
            return true;
        if (fluid.IsBlank || Fluid.IsBlank)
            return false;
        return matchesData ? Fluid.Equals(fluid) : Fluid.Fluid == fluid.Fluid;
    }
}
