using Arc.Api.Tags;
using Arc.Api.Transfer;
using Arc.Api.Util;
using ArcCreate.Fluids;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Packs;
using ConsolesForever.Util.Io;
using ConsolesForever.Util.Text;

namespace ArcCreate.Processing;

public sealed class FluidIngredient
{
    private readonly LiquidBlock _fluid;
    private readonly Tag<Block> _tag;

    private FluidIngredient(LiquidBlock fluid, Tag<Block> tag, long amount)
    {
        _fluid = fluid;
        _tag = tag;
        Amount = amount;
    }

    public long Amount { get; }
    internal string Name => L10N.GetString((_fluid ?? _tag.Values()[0]).GetDescriptionId(-1));

    internal static FluidIngredient Read(JsonValue json)
    {
        long amount = FluidUnits.Read(json);
        string tag = JavaData.JsonString(json, "tag", "");
        return tag.Length > 0
            ? new FluidIngredient(null, TagRegistry.Block(new Identifier(tag)), amount)
            : new FluidIngredient(FluidUnits.FindFluid(JavaData.JsonString(json, "fluid")), null, amount);
    }

    internal bool Matches(FluidVariant fluid)
    {
        return !fluid.IsBlank && (_tag?.Contains(fluid.Fluid) ?? fluid.Fluid == _fluid);
    }
}
