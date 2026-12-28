using Arc.Api.ScreenHandler;
using ArcCreate.Inputs;
using ArcCreate.Redstone.Links;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Players;

namespace ArcCreate.Redstone.Controllers;

public sealed class LinkedControllerItem : Item
{
    internal const int SlotCount = MoveButtons.Count * 2;
    private const string ItemsTag = "LinkedControllerItems";
    private const string SlotTag = "Slot";

    public LinkedControllerItem()
    {
        SetMaxStackSize(1);
    }

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!player.IsSneaking() || hand != InteractionHand.MainHand)
            return new InteractionResultHolder(InteractionResult.Pass, held);
        if (player is ServerPlayer server && player.Abilities.MayBuild)
            server.OpenHandledScreen(new ControllerMenuOpening(held));
        return new InteractionResultHolder(InteractionResult.Success, held);
    }

    internal static ItemInstance FindHeld(Player player)
    {
        ItemInstance held = player.GetMainHandItem();
        if (held.GetItem() is LinkedControllerItem)
            return held;
        held = player.GetOffhandItem();
        return held.GetItem() is LinkedControllerItem ? held : ItemInstance.Empty;
    }

    internal static ItemInstance[] ReadItems(ItemInstance controller)
    {
        var items = new ItemInstance[SlotCount];
        System.Array.Fill(items, ItemInstance.Empty);
        if (controller.Tag?.Get(ItemsTag) is not ListTag list)
            return items;
        for (int i = 0; i < list.Size(); i++)
        {
            CompoundTag entry = list.GetCompound(i);
            int slot = entry.GetByte(SlotTag);
            if (slot >= 0 && slot < SlotCount)
                items[slot] = new ItemInstance(entry);
        }

        return items;
    }

    internal static void WriteItems(ItemInstance controller, ItemInstance[] items)
    {
        var list = new ListTag();
        for (int slot = 0; slot < SlotCount; slot++)
        {
            if (items[slot].IsEmpty())
                continue;
            CompoundTag entry = items[slot].Save(new CompoundTag());
            entry.PutByte(SlotTag, (byte)slot);
            list.Add(entry);
        }

        controller.Tag ??= new CompoundTag();
        controller.Tag.Put(ItemsTag, list);
    }

    internal static FrequencyPair GetFrequencies(ItemInstance[] items, int button)
    {
        return new FrequencyPair(new Frequency(items[button * 2]), new Frequency(items[button * 2 + 1]));
    }

    internal static void Bind(ItemInstance controller, int button, FrequencyPair frequencies)
    {
        ItemInstance[] items = ReadItems(controller);
        items[button * 2] = frequencies.First.Stack;
        items[button * 2 + 1] = frequencies.Second.Stack;
        WriteItems(controller, items);
    }
}
