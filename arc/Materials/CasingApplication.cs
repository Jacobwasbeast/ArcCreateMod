using System.Collections.Generic;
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
        Block made = FindResult(level.GetBlockState(pos).GetBlock(), held);
        if (made == null)
            return InteractionResult.Pass;
        if (level.IsClientSide)
            return InteractionResult.Success;
        level.SetBlock(pos, made.DefaultBlockState, Block.UpdateAll, false);
        SoundType sound = made.GetSoundType();
        level.PlaySound(null, pos, sound.PlaceSound, SoundSource.Blocks, sound.Volume, sound.Pitch, SoundRange);
        if (!player.Abilities.Instabuild)
            held.Shrink(1);
        return InteractionResult.Success;
    }

    private static Block FindResult(Block block, ItemInstance held)
    {
        List<ProcessingRecipe> recipes = ProcessingRecipes.ItemApplication.StartingWith(Item.ByBlock(block));
        foreach (ProcessingRecipe recipe in recipes)
            if (recipe.Ingredients[1].Matches(held))
                return Block.ByItem(recipe.Results[0].Largest.GetItem());
        return null;
    }
}
