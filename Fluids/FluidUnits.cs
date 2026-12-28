using System;
using Arc.Api.Transfer;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Core;
using ConsolesForever.Packs;
using ConsolesForever.Util.Io;

namespace ArcCreate.Fluids;

internal static class FluidUnits
{
    internal const int PerBucket = 1000;
    internal const long Smallest = FluidConstants.Bucket / PerBucket;

    private const string AmountName = "amount";

    internal static bool IsFluid(JsonValue json) => JavaData.JsonMember(json, AmountName) != null;

    internal static long Read(JsonValue json)
    {
        double amount = JavaData.JsonNumber(json, AmountName, 0.0);
        return amount >= 1.0 ? (long)amount * Smallest : throw new FormatException("Invalid fluid amount " + amount);
    }

    internal static LiquidBlock FindFluid(string name)
    {
        return Block.BlockRegistry.Get(new ResourceLocation(name)) as LiquidBlock ??
               throw new FormatException("Unknown fluid " + name);
    }
}
