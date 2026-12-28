using System.Collections.Generic;
using ArcCreate.Brackets;
using ArcCreate.Logistics.Filters;
using ArcCreate.Schematics.Templates;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Schematics.Requirements;

internal static class BlockCosts
{
    internal delegate ItemRequirement Cost(SchematicLevel level, BlockPos pos, BlockState state);

    private const string FilterTag = "Filter";

    private static readonly Dictionary<Block, Cost> s_costs = new();

    internal static void Register(Block block, Cost cost) => s_costs.Add(block, cost);

    internal static ItemRequirement Of(SchematicLevel level, BlockPos pos, BlockState state)
    {
        Block block = state.GetBlock();
        if (block == Blocks.Air)
            return ItemRequirement.None;
        ItemRequirement cost = s_costs.TryGetValue(block, out Cost special)
            ? special(level, pos, state)
            : ItemRequirement.Of(block.GetCloneItemInstance(level, pos, state));
        if (block is not IEntityBlock)
            return cost;
        if (level.GetBlockEntity(pos) is IBracketed { Bracket.State: { } bracket })
            cost = cost.And(ItemRequirement.Of(bracket.GetBlock()));
        return level.FindData(pos) is { } data ? AddFilters(cost, data) : cost;
    }

    private static ItemRequirement AddFilters(ItemRequirement cost, CompoundTag data)
    {
        foreach (string name in data.GetAllKeys())
            if (name.StartsWith(FilterTag, System.StringComparison.Ordinal) &&
                data.Contains(name, Tag.TagCompound) && new ItemInstance(data.GetCompound(name)) is var filter &&
                filter.GetItem() is FilterItem kind)
                cost = cost.And(ItemRequirement.Exactly(filter, kind.SettingsTag));
        return cost;
    }
}
