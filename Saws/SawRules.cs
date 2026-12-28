using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.Plants.Crops;
using ConsolesForever.Blocks.States;

namespace ArcCreate.Saws;

internal static class SawRules
{
    private static readonly Tag<Block> s_logs = TagRegistry.Block(new Identifier("minecraft", "logs"));
    private static readonly Tag<Block> s_leaves = TagRegistry.Block(new Identifier("minecraft", "leaves"));
    private static readonly Tag<Block> s_saplings = TagRegistry.Block(new Identifier("minecraft", "saplings"));
    private static readonly Tag<Block> s_solidCrops = TagRegistry.Block(new Identifier(CreateMod.Id, "solid_crops"));

    internal static bool CanSaw(BlockState state)
    {
        Block block = state.GetBlock();
        return !s_saplings.Contains(block) &&
               (IsLog(state) || s_leaves.Contains(block) || s_solidCrops.Contains(block) || IsTallPlant(state) ||
                block is ChorusPlantBlock);
    }

    internal static bool IsLog(BlockState state)
    {
        Block block = state.GetBlock();
        return block == Blocks.MushroomStem || s_logs.Contains(block);
    }

    internal static bool IsLeaf(BlockState state) => state.GetBlock() is LeafBlock;

    internal static bool IsChorus(BlockState state) => state.GetBlock() is ChorusPlantBlock or ChorusFlowerBlock;

    internal static bool IsTallPlant(BlockState state)
    {
        return state.GetBlock() is BambooBlock or CactusBlock or ReedsBlock or KelpBlock or KelpPlantBlock;
    }
}
