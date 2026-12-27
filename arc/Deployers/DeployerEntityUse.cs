using System.Collections.Generic;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcCreate.Breaking;
using ArcCreate.Settings.Server;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Entities.Mobs.Villagers;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Food;
using ConsolesForever.Levels;

namespace ArcCreate.Deployers;

internal static class DeployerEntityUse
{
    private static readonly Tag<Item> s_drinks = TagRegistry.Item(new Identifier(CreateMod.Id, "deployable_drink"));

    internal static bool IsDrink(ItemInstance stack) => s_drinks.Contains(stack.GetItem());

    internal static bool TryActivate(DeployerPlayer player, DeployerHand hand, BlockPos target, DeployerMode mode)
    {
        Level level = player.Level;
        List<Entity> entities = level.GetEntitiesOfClass(typeof(Entity),
            AABB.NewTemp(target.X, target.Y, target.Z, target.X + 1.0, target.Y + 1.0, target.Z + 1.0));
        if (entities.Count == 0)
            return false;
        Entity entity = entities[level.Random.NextInt(entities.Count)];
        List<ItemInstance> drops = BlockDrops.Begin();
        try
        {
            if (mode == DeployerMode.Use)
                return Interact(player, entity) || entity is Player fed && Feed(player, hand, fed);
            Attack(player, entity);
            return true;
        }
        finally
        {
            BlockDrops.End();
            player.Keep(drops);
        }
    }

    private static bool Interact(DeployerPlayer player, Entity entity)
    {
        if (player.InteractOn(entity, InteractionHand.MainHand) != (uint)InteractionResult.Success)
            return false;
        if (entity is AbstractVillager villager && villager.GetTradingPlayer() == player)
            villager.SetTradingPlayer(null);
        return true;
    }

    private static bool Feed(DeployerPlayer player, DeployerHand hand, Player fed)
    {
        ItemInstance held = player.GetMainHandItem();
        if (!IsDrink(held) && !(held.GetItem() is FoodItem food && food.CanEat(fed)))
            return false;
        hand.Used = held.Copy();
        player.SetItemInHand(InteractionHand.MainHand, held.FinishUsingItem(player.Level, fed));
        return true;
    }

    private static void Attack(DeployerPlayer player, Entity entity)
    {
        player.Attack(entity);
        if (entity is not LivingEntity living)
            return;
        if (living.LastHurtByPlayer == player)
        {
            living.LastHurtByPlayer = null;
            living.LastHurtByPlayerTime = 0;
        }

        string forgiving = WorldRules.Get(player.Level, WorldRules.ForgivesDeployers);
        if (entity is not Mob mob || forgiving != WorldRules.Everything &&
            (forgiving != WorldRules.OnlyCreepers || mob is not Creeper))
            return;
        mob.SetLastHurtByMob(null);
        mob.SetTarget(null);
    }
}
