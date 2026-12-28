using System;
using Arc.Api.Tags;
using Arc.Api.Transfer;
using Arc.Api.Util;
using ArcCreate.Fluids;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Nbt;
using ConsolesForever.Packs;
using ConsolesForever.Util.Io;
using ConsolesForever.Util.Text;

namespace ArcCreate.Processing;

public sealed class FluidIngredient
{
    private readonly LiquidBlock _fluid;
    private readonly Tag<Block> _tag;
    private readonly FluidVariant _exact;

    private FluidIngredient(LiquidBlock fluid, Tag<Block> tag, long amount)
    {
        _fluid = fluid;
        _tag = tag;
        Amount = amount;
    }

    internal FluidIngredient(FluidVariant exact, long amount) : this(exact.Fluid, null, amount)
    {
        _exact = exact;
    }

    public long Amount { get; }
    internal string Name => L10N.GetString((_fluid ?? _tag.Values()[0]).GetDescriptionId(-1));

    internal static FluidIngredient Read(JsonValue json)
    {
        long amount = FluidUnits.Read(json);
        string tag = JavaData.JsonString(json, "tag", "");
        if (tag.Length > 0)
            return new FluidIngredient(null, TagRegistry.Block(new Identifier(tag)), amount);
        LiquidBlock fluid = FluidUnits.FindFluid(JavaData.JsonString(json, "fluid"));
        string data = JavaData.JsonString(json, "data", "");
        return data.Length > 0
            ? new FluidIngredient(FluidVariant.Of(fluid, ReadData(data)), amount)
            : new FluidIngredient(fluid, null, amount);
    }

    private static CompoundTag ReadData(string data)
    {
        return TagParser.ParseCompound(data) ?? throw new FormatException("Invalid fluid data " + data);
    }

    internal bool Matches(FluidVariant fluid)
    {
        if (_exact != null)
            return _exact.Equals(fluid);
        return !fluid.IsBlank && (_tag?.Contains(fluid.Fluid) ?? fluid.Fluid == _fluid);
    }
}
