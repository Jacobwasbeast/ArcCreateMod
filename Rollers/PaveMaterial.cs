using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Logistics;
using ArcCreate.Logistics.Filters;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.Building.Falling;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Rollers;

internal sealed class PaveMaterial
{
    internal const string FilterTag = "Filter";
    private const string SlabSuffix = "_slab";
    private const string PlanksSuffix = "_planks";
    private const string PluralSuffix = "s";

    private static readonly Dictionary<Block, Block> s_slabs = new();

    private readonly ItemFilter _filter = new(FilterTag);
    private readonly Predicate<ItemInstance> _accepts;

    internal PaveMaterial(CompoundTag tag)
    {
        _filter.Load(tag);
        _accepts = _filter.Accepts;
        State = FindState(_filter.Item);
    }

    internal BlockState State { get; }

    internal BlockState Slab => (FindSlab(State.GetBlock()) as SlabBlock)?.GetHalf().DefaultBlockState
        .SetValue(HalfSlabBlock.Type, HalfSlabBlock.Bottom);

    internal bool IsMissing => State.GetMaterial() == Material.Air;
    internal bool Falls => State.GetBlock() is FallingBlock;

    internal static bool IsPavable(Level level, BlockPos pos, ItemInstance item)
    {
        BlockState state = FindState(item);
        Block block = state.GetBlock();
        if (state.GetMaterial() == Material.Air || block is IEntityBlock or StairBlock)
            return false;
        AABB shape = block.GetShape(state, level, pos);
        return shape is { MinX: 0.0, MinY: 0.0, MinZ: 0.0, MaxX: 1.0, MaxY: 1.0, MaxZ: 1.0 } &&
               HasCollision(level, pos, state);
    }

    internal bool IsStocked(ActorContext context)
    {
        return !ItemStorages.Take(context.Contraption.Storage.AllItems, 1, true, _accepts, true).IsEmpty();
    }

    internal bool TakeOne(ActorContext context)
    {
        return !ItemStorages.Take(context.Contraption.Storage.AllItems, 1, true, _accepts).IsEmpty();
    }

    internal bool IsMadeOf(BlockState state) => WholeOf(state.GetBlock()) == State.GetBlock();

    internal bool IsSlab(BlockState state)
    {
        return state.GetBlock() is SlabBlock slab && slab.GetHalf() == FindSlab(State.GetBlock());
    }

    private static bool HasCollision(Level level, BlockPos pos, BlockState state)
    {
        var boxes = new List<AABB>();
        state.GetBlock().AddCollisionAABBs(state, level, pos,
            AABB.NewTemp(pos.X, pos.Y, pos.Z, pos.X + 1.0, pos.Y + 1.0, pos.Z + 1.0), boxes, null, true);
        return boxes.Count > 0;
    }

    private static BlockState FindState(ItemInstance item)
    {
        return item.GetItem() is BlockItem placed ? WholeOf(placed.Block).DefaultBlockState
            : Blocks.Air.DefaultBlockState;
    }

    private static Block WholeOf(Block block) => block is SlabBlock slab ? slab.GetDouble() ?? block : block;

    private static Block FindSlab(Block block)
    {
        if (block is SlabBlock slab)
            return slab.GetHalf();
        if (s_slabs.TryGetValue(block, out Block found))
            return found;
        string name = Block.BlockRegistry.GetKey(block).ToString();
        found = FindNamed(name + SlabSuffix);
        if (found == null && name.EndsWith(PluralSuffix, StringComparison.Ordinal))
            found = FindNamed(name[..^PluralSuffix.Length] + SlabSuffix);
        if (found == null && name.EndsWith(PlanksSuffix, StringComparison.Ordinal))
            found = FindNamed(name[..^PlanksSuffix.Length] + SlabSuffix);
        s_slabs.Add(block, found);
        return found;
    }

    private static Block FindNamed(string name)
    {
        var location = new ResourceLocation(name);
        return Block.BlockRegistry.ContainsKey(location) ? Block.BlockRegistry.Get(location) : null;
    }
}
