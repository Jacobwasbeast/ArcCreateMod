using Arc.Api.Transfer;
using ArcCreate.Fluids;
using ConsolesForever.Nbt;
using ConsolesForever.Packs;
using ConsolesForever.Util.Io;

namespace ArcCreate.Processing;

public sealed class FluidResult
{
    private const string AmountTag = "Amount";

    internal FluidResult(FluidVariant fluid, long amount)
    {
        Fluid = fluid;
        Amount = amount;
    }

    public FluidVariant Fluid { get; }
    public long Amount { get; }

    internal static FluidResult Load(CompoundTag tag) => new(FluidTags.Load(tag), tag.GetLong(AmountTag));

    internal CompoundTag Save()
    {
        CompoundTag tag = FluidTags.Save(Fluid);
        tag.PutLong(AmountTag, Amount);
        return tag;
    }

    internal static FluidResult Read(JsonValue json)
    {
        return new FluidResult(FluidVariant.Of(FluidUnits.FindFluid(JavaData.JsonString(json, "id"))),
            FluidUnits.Read(json));
    }
}
