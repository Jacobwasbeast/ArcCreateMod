using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Materials;
using ConsolesForever.Levels;

namespace ArcCreate.Equipment.Growing;

public sealed class TreeFertilizerItem : Item
{
    private const int Sparkles = 100;

    internal static Item Fertilizer { get; private set; }

    internal static void Register()
    {
        Fertilizer = CreateRegistry.AddItem("tree_fertilizer", new TreeFertilizerItem());
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() is not SaplingBlock sapling)
            return InteractionResult.Pass;
        if (simulate)
            return InteractionResult.Success;
        if (level.IsClientSide)
        {
            BoneMealItem.AddGrowthParticles(level, pos, Sparkles);
            return InteractionResult.Success;
        }

        Plant(level, pos, sapling, Dream(level, pos, state, sapling));
        if (!player.IsCreative())
            player.GetItemInHand(hand).Shrink(1);
        return InteractionResult.Success;
    }

    private static DreamLevel Dream(Level level, BlockPos pos, BlockState state, SaplingBlock sapling)
    {
        var dream = new DreamLevel(level, GetSoil(level.GetBlockState(pos.Below())));
        var root = new BlockPos(0, DreamLevel.GroundLevel, 0);
        for (int x = -1; x <= 1; x++)
            for (int z = -1; z <= 1; z++)
                if (level.GetBlockState(pos.Offset(x, 0, z)).GetBlock() == sapling)
                    dream.SetBlock(root.Offset(x, 0, z), state, 0, false);
        sapling.GrowTree(dream, root, state, level.Random, false);
        return dream;
    }

    private static BlockState GetSoil(BlockState below)
    {
        Block block = below.GetBlock();
        return DirtBlock.IsDirt(block) || block == Blocks.GrassBlock || block == Blocks.Mycelium
            ? Blocks.Dirt.DefaultBlockState
            : below;
    }

    private static void Plant(Level level, BlockPos pos, Block sapling, DreamLevel dream)
    {
        foreach (KeyValuePair<BlockPos, BlockState> grown in dream.Grown)
        {
            BlockPos at = grown.Key.Offset(pos.X, pos.Y - DreamLevel.GroundLevel, pos.Z);
            BlockState old = level.GetBlockState(at);
            if (old.GetBlock().IsIndestructible())
                continue;
            if (!grown.Value.IsSolidBlockingCube() && old.GetClipAABB(level, at) != null)
                continue;
            level.DestroyBlock(at, IsWorthDropping(old, grown.Value, sapling));
            level.SetBlockAndUpdate(at, grown.Value);
        }
    }

    private static bool IsWorthDropping(BlockState old, BlockState grown, Block sapling)
    {
        Block block = old.GetBlock();
        return block != sapling && block != grown.GetBlock() && block is not LeafBlock &&
               !old.GetMaterial().IsReplaceable();
    }
}
