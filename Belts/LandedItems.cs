using ArcCreate.Logistics;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcCreate.Belts;

internal static class LandedItems
{
    internal const double RestingHeight = 13.0 / 16.0;

    internal static void Catch(IBeltTarget target, Entity entity, Direction movement, BlockPos pos, double height)
    {
        ItemInstance loose = LooseItems.Find(entity);
        if (loose.IsEmpty() || !target.CanReceive(movement) ||
            !LooseItems.Settle(entity, pos.X + 0.5, pos.Y + height, pos.Z + 0.5))
            return;
        var item = new BeltItem(loose.Copy(), entity.Level.Random);
        target.Receive(item, movement);
        LooseItems.Leave(entity, item.Stack);
    }
}
