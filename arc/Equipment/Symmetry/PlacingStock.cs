using ConsolesForever.Blocks;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcCreate.Equipment.Symmetry;

internal readonly struct PlacingStock
{
    private readonly Inventory _inventory;
    private readonly ItemInstance _placing;

    internal PlacingStock(Player player, Block placed)
    {
        _inventory = player.Inventory;
        _placing = Places(player.GetMainHandItem(), placed) || !Places(player.GetOffhandItem(), placed)
            ? player.GetMainHandItem()
            : player.GetOffhandItem();
    }

    internal bool TryTake()
    {
        if (_placing.IsEmpty())
            return false;
        if (TryTake(_placing))
            return true;
        for (uint slot = 0; slot < _inventory.GetContainerSize(); slot++)
            if (TryTake(_inventory.GetItem(slot)))
                return true;
        return false;
    }

    private bool TryTake(ItemInstance stack)
    {
        if (stack.IsEmpty() || stack.GetItem() != _placing.GetItem() || stack.AuxValue != _placing.AuxValue ||
            stack == _placing && stack.Count <= 1)
            return false;
        stack.Shrink(1);
        _inventory.SetChanged();
        return true;
    }

    private static bool Places(ItemInstance stack, Block block)
    {
        return !stack.IsEmpty() && stack.GetItem() is BlockItem item && item.Block == block;
    }
}
