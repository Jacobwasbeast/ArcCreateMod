using Arc.Api.Transfer;
using ArcCreate.Packages;
using ConsolesForever.Items;

namespace ArcCreate.Logistics.Filters;

internal sealed class PackageTest : FilterTest
{
    private readonly string _address;

    internal PackageTest(string address)
    {
        _address = address;
    }

    internal override bool Accepts(ItemInstance stack, bool matchesData)
    {
        return PackageItem.IsPackage(stack) && PackageAddress.Matches(stack, _address);
    }

    internal override bool Accepts(FluidVariant fluid, bool matchesData) => false;
}
