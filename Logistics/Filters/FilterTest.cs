using Arc.Api.Transfer;
using ConsolesForever.Items;

namespace ArcCreate.Logistics.Filters;

internal abstract class FilterTest
{
    internal static FilterTest Of(ItemInstance filter)
    {
        return filter.GetItem() is FilterItem item && filter.HasTag() ? item.MakeTest(filter) : new SampleTest(filter);
    }

    internal abstract bool Accepts(ItemInstance stack, bool matchesData);

    internal abstract bool Accepts(FluidVariant fluid, bool matchesData);
}
