using ArcCreate.Belts;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Logistics.Depots;

internal static class DepotHands
{
    internal static IWorldlyContainer FindContainer(Level level, BlockPos pos)
    {
        return (level.GetBlockEntity(pos) as IDepot)?.Items.Container;
    }

    internal static int GetSignal(Level level, BlockPos pos)
    {
        return level.GetBlockEntity(pos) is IDepot depot ? depot.Items.Signal : 0;
    }

    internal static bool CanUse(Level level, BlockPos pos, Player player)
    {
        return level.GetBlockEntity(pos) is IDepot depot &&
               (!depot.Items.IsEmpty || !player.GetMainHandItem().IsEmpty());
    }

    internal static bool Use(Level level, BlockPos pos, Player player, InteractionHand hand, Direction side)
    {
        if (side != Direction.UP || !player.Abilities.MayBuild)
            return false;
        if (!level.IsClientSide && level.GetBlockEntity(pos) is IDepot depot)
            depot.Items.Use(player, hand);
        return true;
    }

    internal static void Catch(Level level, Entity entity)
    {
        if (level.IsClientSide || LooseItems.Find(entity).IsEmpty())
            return;
        var pos = new BlockPos(entity);
        if (level.GetBlockEntity(pos) is IDepot depot)
            LandedItems.Catch(depot, entity, Direction.Down, pos, LandedItems.RestingHeight);
    }

    internal static void DropItems(Level level, BlockPos pos)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is IDepot depot)
            depot.Items.DropAll();
    }
}
