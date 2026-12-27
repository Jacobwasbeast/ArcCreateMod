using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Fluids.Potions;
using ArcCreate.Settings.Server;
using ConsolesForever.Items;
using ConsolesForever.Items.Brewing;
using ConsolesForever.Util;

namespace ArcCreate.Processing;

internal static class PotionMixing
{
    internal static void AddRecipes(List<ProcessingRecipe> recipes)
    {
        if (!RecipeSettings.BrewsInMixer.IsOn)
            return;
        foreach (Item bottle in new[] { Items.Potion, Items.SplashPotion, Items.LingeringPotion })
            foreach (PotionBrewingMix<Potion> mix in PotionBrewing.PotionMixes)
                Add(recipes, mix.Ingredient, PotionFluid.Of(mix.From, bottle), PotionFluid.Of(mix.Result, bottle));
        foreach (PotionBrewingMix<Item> mix in PotionBrewing.ContainerMixes)
            foreach (Potion potion in Potion.PotionRegistry.KeySet().Values)
                if (potion != Potions.Empty)
                    Add(recipes, mix.Ingredient, PotionFluid.Of(potion, mix.From), PotionFluid.Of(potion, mix.Result));
    }

    private static void Add(List<ProcessingRecipe> recipes, Predicate<ItemInstance> ingredient, FluidVariant from,
        FluidVariant made)
    {
        if (ingredient is ItemInstancePredicate { Item: { } item })
            recipes.Add(ProcessingRecipe.FromBrewing(new ItemIngredient(new List<Item> { item }), from, made));
    }
}
