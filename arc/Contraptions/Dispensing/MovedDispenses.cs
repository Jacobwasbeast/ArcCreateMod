using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Items;

namespace ArcCreate.Contraptions.Dispensing;

internal static class MovedDispenses
{
    private static readonly Dictionary<Item, MovedDispense> s_dispenses = new();

    internal static void Register()
    {
        BehaviorRegistry game = DispenserBlock.DispenserRegistry;
        var eggs = new SpawnEggDispense();
        foreach (SpawnEggItem egg in SpawnEggItem.Eggs)
            s_dispenses[egg] = eggs;
        s_dispenses[Item.ByBlock(Blocks.Tnt)] = new TntDispense();
        s_dispenses[Items.Fireworks] = new FireworkDispense();
        s_dispenses[Items.FireCharge] = new FireChargeDispense();
        s_dispenses[Items.Bucket] = new FillingDispense(game.Get(Items.Bucket));
        s_dispenses[Items.GlassBottle] = new FillingDispense(game.Get(Items.GlassBottle));
    }

    internal static MovedDispense Find(Item item)
    {
        if (s_dispenses.TryGetValue(item, out MovedDispense known))
            return known;
        MovedDispense found = Convert(DispenserBlock.DispenserRegistry, item);
        s_dispenses.Add(item, found);
        return found;
    }

    private static MovedDispense Convert(BehaviorRegistry game, Item item)
    {
        if (!game.TryGetValue(item, out DispenseItemBehavior behaviour))
            return MovedDispense.Ordinary;
        return behaviour is AbstractProjectileDispenseBehavior projectile
            ? new ProjectileDispense(projectile)
            : new GameDispense(behaviour);
    }
}
