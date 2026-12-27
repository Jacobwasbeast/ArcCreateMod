using Arc.Api.Networking;
using Arc.Api.Util;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Equipment.Clipboards;

internal static class ClipboardChannel
{
    private const double Reach = 20.0;
    private const int HotbarSlots = 9;

    internal static Identifier Edit { get; } = new(CreateMod.Id, "clipboard_edit");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Edit, (server, player, handler, buffer, sender) =>
        {
            CompoundTag tag = buffer.ReadNbt();
            ClipboardContent content = tag == null ? null : ClipboardContent.Load(tag);
            int slot = buffer.ReadVarInt();
            if (slot < 0)
                EditBlock(player, buffer.ReadBlockPos(), content);
            else if (slot < HotbarSlots)
                EditItem(player.Inventory.GetItem((uint)slot), content);
        });
    }

    internal static PacketByteBuf WriteEdit(ClipboardContent content, int slot)
    {
        return PacketByteBufs.Create().WriteNbt(content?.Save()).WriteVarInt(slot);
    }

    internal static PacketByteBuf WriteEdit(ClipboardContent content, BlockPos pos)
    {
        return WriteEdit(content, -1).WriteBlockPos(pos);
    }

    private static void EditBlock(Player player, BlockPos pos, ClipboardContent content)
    {
        if (player.IsSpectator() || !player.Level.HasChunkAt(pos) ||
            pos.DistSqr(player.X, player.Y, player.Z) > Reach * Reach ||
            player.Level.GetBlockEntity(pos) is not ClipboardBlockEntity clipboard)
            return;
        if (Accept(clipboard.Content, content))
            clipboard.Write(content, player);
    }

    private static void EditItem(ItemInstance clipboard, ClipboardContent content)
    {
        if (clipboard.GetItem() is ClipboardItem && Accept(ClipboardContent.Of(clipboard), content))
            ClipboardContent.Put(clipboard, content);
    }

    private static bool Accept(ClipboardContent current, ClipboardContent edited)
    {
        if (current?.IsReadOnly == true)
            return false;
        if (edited != null)
            edited.CopiedValues = current?.CopiedValues;
        return true;
    }
}
