using System;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.Plants.Crops;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Harvesters;

internal static class CropRules
{
    private const string AgeName = "age";
    private const int PickedBerryAge = 1;

    private static readonly Tag<Block> s_nonHarvestable =
        TagRegistry.Block(new Identifier(CreateMod.Id, "non_harvestable"));

    internal static bool IsHarvestable(BlockState state)
    {
        return state.GetMaterial() != Material.Air && !s_nonHarvestable.Contains(state.GetBlock());
    }

    internal static bool IsRipeCrop(Level level, BlockPos pos, BlockState state)
    {
        Block block = state.GetBlock();
        if (block is CropBlock crop)
            return crop.IsMaxAge(state);
        return FindAge(state) is { } age && state.GetValue(age) == age.GetPossibleValues().Count - 1 &&
               (block is CocoaBlock || !Collision.Exists(level, pos));
    }

    internal static bool IsCuttable(Level level, BlockPos pos, BlockState state)
    {
        Block block = state.GetBlock();
        if (block is ReedsBlock or LeafBlock)
            return true;
        if (block is CropBlock or CocoaBlock || Collision.Exists(level, pos))
            return false;
        return IsClimbing(block) || block is Bush and not (Coral or CoralFan) && FindAge(state) == null;
    }

    internal static BlockState Cut(Level level, BlockPos pos, BlockState state)
    {
        Block block = state.GetBlock();
        if (block is ReedsBlock || IsClimbing(block) || FindAge(state) is not { } age ||
            block is not CocoaBlock && Collision.Exists(level, pos))
            return Blocks.Air.DefaultBlockState;
        return state.SetValue(age, block is SweetBerryBushBlock ? PickedBerryAge : 0);
    }

    private static bool IsClimbing(Block block) => block is KelpPart or NetherVinesPart;

    private static AbstractProperty<int> FindAge(BlockState state)
    {
        foreach (Property property in state.GetProperties())
            if (property is AbstractProperty<int> number &&
                string.Equals(property.GetName(), AgeName, StringComparison.Ordinal))
                return number;
        return null;
    }
}
