using Arc.Api.Transfer;

namespace ArcCreate.Fluids;

internal static class FluidUnits
{
    internal const int PerBucket = 1000;
    internal const long Smallest = FluidConstants.Bucket / PerBucket;
}
