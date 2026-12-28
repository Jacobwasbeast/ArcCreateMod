using Arc.Api.ObjectBuilder;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;

namespace ArcCreate.Equipment.Goggles;

internal sealed class GogglesItem : Item
{
    private GogglesItem()
    {
        MaxStackSize = 1;
        DispenserBlock.DispenserRegistry.Add(this, new ArmorDispenseItemBehavior());
    }

    internal static Item Goggles { get; private set; }

    internal static void Register()
    {
        Goggles = new ArcItemSettings().EquipmentSlot(stack => EquipmentSlot.Head).Apply(new GogglesItem());
        CreateRegistry.AddItem("goggles", Goggles);
    }

    internal static bool IsWorn(Player player) => player.GetItemSlot(EquipmentSlot.Head).GetItem() == Goggles;

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData)
    {
        return CanSwap(tooltipData.Player) ? StringId.TooltipsEquip : null;
    }

    public override bool TestUse(Level level, Player player, InteractionHand hand) => CanSwap(player);

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!CanSwap(player))
            return new InteractionResultHolder(InteractionResult.Fail, held);
        ItemInstance worn = player.GetItemSlot(EquipmentSlot.Head);
        player.SetItemSlot(EquipmentSlot.Head, held.Copy());
        player.OnEquipArmor(held);
        held.SetCount(0);
        return new InteractionResultHolder(InteractionResult.Success, worn.IsEmpty() ? held : worn);
    }

    private static bool CanSwap(Player player)
    {
        ItemInstance worn = player.GetItemSlot(EquipmentSlot.Head);
        return worn.GetItem() != Goggles && !EnchantmentHelper.HasBindingCurse(worn);
    }
}
