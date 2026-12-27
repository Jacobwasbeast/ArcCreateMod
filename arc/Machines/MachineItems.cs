using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Machines;

internal static class MachineItems
{
    internal static IMachine Find(LevelSource level, BlockPos pos) => level.GetBlockEntity(pos) as IMachine;

    internal static void DropContents(Level level, BlockPos pos)
    {
        if (!level.IsClientSide && Find(level, pos) is { } machine)
            Containers.DropContents(level, pos, machine.Inventory);
    }

    internal static bool Catch(Level level, BlockPos pos, Entity entity)
    {
        if (level.IsClientSide || entity is not ItemEntity dropped || dropped.Removed ||
            Find(level, pos) is not { } machine)
            return false;
        ItemInstance stack = dropped.GetItem().Copy();
        machine.Inventory.Insert(stack);
        if (stack.IsEmpty())
            dropped.Remove();
        else if (stack.GetCount() < dropped.GetItem().GetCount())
            dropped.SetItem(stack);
        return true;
    }

    internal static void Give(Player player, Level level, ItemInstance stack)
    {
        player.Inventory.PlaceItemBackInInventory(level, stack);
    }
}
