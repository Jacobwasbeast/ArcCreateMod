using System.Collections.Generic;
using ArcCreate.Advancements;
using ArcCreate.Deployers;
using ArcCreate.Processing;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Materials;

internal static class CasingApplication
{
    private const float SoundRange = 16.0f;

    internal static InteractionResult Use(Player player, Level level, InteractionHand hand, HitResult hit)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (held.IsEmpty() || player.IsSpectator() || !player.Abilities.MayBuild)
            return InteractionResult.Pass;
        BlockPos pos = hit.AsBlockPos;
        Block block = level.GetBlockState(pos).GetBlock();
        if (block == Blocks.Air || DeployerRecipes.Find(ProcessingRecipes.ItemApplication,
                new ItemInstance(Item.ByBlock(block)), held) is not { } recipe)
            return InteractionResult.Pass;
        if (level.IsClientSide)
            return InteractionResult.Success;
        level.DestroyBlock(pos, false);
        foreach (ItemInstance left in Transform(player, level, pos, recipe))
            Block.PopResource(level, pos, left);
        if (!player.Abilities.Instabuild && !recipe.KeepsHeldItem)
            Spend(player, level, hand, held);
        return InteractionResult.Success;
    }

    private static List<ItemInstance> Transform(Player player, Level level, BlockPos pos, ProcessingRecipe recipe)
    {
        var results = new List<ItemInstance>();
        recipe.Apply(1, level.Random, results);
        if (results.Count == 0 || results[0].GetItem() is not BlockItem made)
            return results;
        results.RemoveAt(0);
        level.SetBlock(pos, made.Block.DefaultBlockState, Block.UpdateAll, false);
        CasingAdvancements.Find(new ItemInstance(made))?.AwardTo(player);
        SoundType sound = made.Block.GetSoundType();
        level.PlaySound(null, pos, sound.PlaceSound, SoundSource.Blocks, sound.Volume, sound.Pitch, SoundRange);
        return results;
    }

    private static void Spend(Player player, Level level, InteractionHand hand, ItemInstance held)
    {
        if (held.IsDamageableItem())
        {
            held.HurtAndBreak(1, player);
            return;
        }

        Item remainder = held.GetItem().CraftingRemainingItem;
        held.Shrink(1);
        if (remainder != null)
            player.Inventory.PlaceItemBackInInventory(level, new ItemInstance(remainder));
    }
}
