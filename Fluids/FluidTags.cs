using Arc.Api.Transfer;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Fluids;

internal static class FluidTags
{
    private const string NameTag = "Fluid";
    private const string DataTag = "Data";

    internal static FluidVariant Load(CompoundTag tag)
    {
        string name = tag.GetString(NameTag);
        return name.Length > 0 && Block.BlockRegistry.Get(new ResourceLocation(name)) is LiquidBlock fluid
            ? FluidVariant.Of(fluid, tag.Contains(DataTag) ? tag.GetCompound(DataTag) : null)
            : FluidVariant.Blank;
    }

    internal static CompoundTag Save(FluidVariant fluid)
    {
        var tag = new CompoundTag();
        if (fluid.IsBlank)
            return tag;
        tag.PutString(NameTag, Block.BlockRegistry.GetKey(fluid.Fluid).ToString());
        if (fluid.Tag is { } data)
            tag.Put(DataTag, data);
        return tag;
    }
}
