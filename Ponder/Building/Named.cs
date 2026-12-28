using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Building;

internal static class Named
{
    private const string Vanilla = "minecraft";

    internal static BlockState Block(string name) => FindBlock(CreateMod.Id, name);

    internal static BlockState VanillaBlock(string name) => NamedStates.Read(Vanilla + ":" + name);

    internal static LiquidBlock Fluid(string name) => (LiquidBlock)Block(name).GetBlock();

    internal static LiquidBlock VanillaFluid(string name) => (LiquidBlock)VanillaBlock(name).GetBlock();

    internal static ItemInstance Item(string name, int count = 1) => FindItem(CreateMod.Id, name, count);

    internal static ItemInstance VanillaItem(string name, int count = 1) => FindItem(Vanilla, name, count);

    private static BlockState FindBlock(string nameSpace, string name)
    {
        Block block = ConsolesForever.Blocks.Block.BlockRegistry.Get(new ResourceLocation(nameSpace, name));
        return (block ?? Blocks.Air).DefaultBlockState;
    }

    private static ItemInstance FindItem(string nameSpace, string name, int count)
    {
        Item item = ConsolesForever.Items.Item.ByRegistryName(nameSpace + ":" + name);
        return item == null ? ItemInstance.Empty : new ItemInstance(item, count);
    }
}
