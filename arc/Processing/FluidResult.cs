using Arc.Api.Transfer;
using ArcCreate.Fluids;
using ConsolesForever.Packs;
using ConsolesForever.Util.Io;

namespace ArcCreate.Processing;

public sealed class FluidResult
{
    internal FluidResult(FluidVariant fluid, long amount)
    {
        Fluid = fluid;
        Amount = amount;
    }

    public FluidVariant Fluid { get; }
    public long Amount { get; }

    internal static FluidResult Read(JsonValue json)
    {
        return new FluidResult(FluidVariant.Of(FluidUnits.FindFluid(JavaData.JsonString(json, "id"))),
            FluidUnits.Read(json));
    }
}
