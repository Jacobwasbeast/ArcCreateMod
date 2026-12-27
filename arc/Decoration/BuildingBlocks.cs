using Arc.Api.ObjectBuilder;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Items;

namespace ArcCreate.Decoration;

internal static class BuildingBlocks
{
    internal static T Add<T>(string name, T block, ArcBlockSettings settings) where T : Block
    {
        CreateRegistry.AddBlock(name, block, settings);
        CreateRegistry.AddBuildingItem(name, new BlockItem(block));
        return block;
    }

    internal static StairBlock AddStairs(string name, Block full, ArcBlockSettings settings)
    {
        return Add(name, new StairBlock(full.DefaultBlockState), settings);
    }

    internal static SlabBlock AddSlab(string name, Block full, ArcBlockSettings settings)
    {
        var half = new SlabBlock(full.Material, full.MaterialColor, LegacyFamily.None, 0);
        return AddSlab(name, half, new SlabBlock(half, null), settings);
    }

    internal static SlabBlock AddSlab(string name, SlabBlock half, SlabBlock whole, ArcBlockSettings settings)
    {
        CreateRegistry.AddBlock(name, half, settings);
        CreateRegistry.AddBlock("double_" + name, whole, settings);
        whole.SetIdentity(CreateMod.Id + ":" + name, "");
        CreateRegistry.AddBuildingItem(name, new SlabBlockItem(half));
        return half;
    }

    internal static WallBlock AddWall(string name, Block full, ArcBlockSettings settings)
    {
        return Add(name, new WallBlock(full), settings);
    }
}
