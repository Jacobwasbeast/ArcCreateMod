using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.Building.Falling;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Items;

namespace ArcCreate.Schematics.Requirements;

internal static class GameBlockCosts
{
    private const int HalvesPerSlab = 2;
    private const int PlantsPerTallPlant = 2;

    internal static void Register()
    {
        foreach (Block block in Block.BlockRegistry.InverseRegistry.Keys)
            if (Find(block) is { } cost)
                BlockCosts.Register(block, cost);
    }

    private static BlockCosts.Cost Find(Block block)
    {
        return block switch
        {
            LiquidBlock => (level, pos, state) => ItemRequirement.Invalid,
            HalfSlabBlock slab when slab.IsFullSize() => (level, pos, state) => Scale(
                block.GetCloneItemInstance(level, pos, state), HalvesPerSlab),
            TurtleEggBlock => (level, pos, state) =>
                ItemRequirement.Of(block, state.GetValue(TurtleEggBlock.EggCount) + 1),
            SeaPickle => (level, pos, state) => ItemRequirement.Of(block, state.GetValue(SeaPickle.Count) + 1),
            SnowLayerBlock => (level, pos, state) =>
                ItemRequirement.Of(block, state.GetValue(SnowLayerBlock.Layers)),
            GrassPathBlock => (level, pos, state) => ItemRequirement.Of(Blocks.Dirt),
            FlowerPotBlock { Content: { } plant } => (level, pos, state) =>
                ItemRequirement.Of(Items.FlowerPot).And(ItemRequirement.Of(plant)),
            BannerBlock => (level, pos, state) =>
                ItemRequirement.Exactly(block.GetCloneItemInstance(level, pos, state)),
            _ when block == Blocks.TallGrass => (level, pos, state) =>
                ItemRequirement.Of(Blocks.Grass, PlantsPerTallPlant),
            _ when block == Blocks.LargeFern => (level, pos, state) =>
                ItemRequirement.Of(Blocks.Fern, PlantsPerTallPlant),
            _ when block == Blocks.SoulWallTorch => (level, pos, state) => ItemRequirement.Of(Blocks.SoulTorch),
            _ when block == Blocks.PistonHead || block == Blocks.MovingPiston => (level, pos, state) =>
                ItemRequirement.Invalid,
            _ => null
        };
    }

    private static ItemRequirement Scale(ItemInstance stack, int count)
    {
        stack.Count = count;
        return ItemRequirement.Of(stack);
    }
}
