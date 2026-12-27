using System.Collections.Generic;
using ArcCreate.Packages;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Logistics;

internal static class LooseItems
{
    internal static ItemInstance Find(Entity entity)
    {
        if (entity.Removed)
            return ItemInstance.Empty;
        return entity switch
        {
            ItemEntity dropped => dropped.GetItem(),
            PackageEntity package => package.Box,
            _ => ItemInstance.Empty
        };
    }

    internal static Entity FindIn(Level level, AABB area)
    {
        List<Entity> found = level.GetEntitiesOfClass(typeof(ItemEntity), area);
        if (found.Count == 0)
            found = level.GetEntitiesOfClass(typeof(PackageEntity), area);
        return found.Count == 0 ? null : found[0];
    }

    internal static bool Settle(Entity entity, double x, double y, double z)
    {
        return entity is not PackageEntity package || package.Settle(Vec3.NewTemp(x, y, z));
    }

    internal static void Leave(Entity entity, ItemInstance left)
    {
        if (left.IsEmpty())
            entity.Remove();
        else if (entity is ItemEntity dropped && left.GetCount() != dropped.GetItem().GetCount())
            dropped.SetItem(left);
    }
}
