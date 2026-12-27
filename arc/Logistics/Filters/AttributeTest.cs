using Arc.Api.Transfer;
using ArcCreate.Logistics.Filters.Attributes;
using ConsolesForever.Items;

namespace ArcCreate.Logistics.Filters;

internal sealed class AttributeTest : FilterTest
{
    private readonly AttributeFilter _filter;

    internal AttributeTest(AttributeFilter filter)
    {
        _filter = filter;
    }

    internal override bool Accepts(ItemInstance stack, bool matchesData)
    {
        bool stopsAt = _filter.Mode != AttributeMode.AllowAll;
        foreach (AttributeChoice choice in _filter.Choices)
            if (choice.Attribute.AppliesTo(stack) != choice.IsOpposite == stopsAt)
                return _filter.Mode == AttributeMode.AllowAny;
        return _filter.Mode != AttributeMode.AllowAny;
    }

    internal override bool Accepts(FluidVariant fluid, bool matchesData) => false;
}
