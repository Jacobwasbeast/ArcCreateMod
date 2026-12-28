using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Inputs;
using ArcCreate.Redstone.Links;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Server.Players;

namespace ArcCreate.Redstone.Controllers;

internal static class ControllerPackets
{
    private const double BindReach = 16.0;

    internal static Identifier Press { get; } = new(CreateMod.Id, "controller_press");
    internal static Identifier Bind { get; } = new(CreateMod.Id, "controller_bind");
    internal static Identifier Leave { get; } = new(CreateMod.Id, "controller_leave");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Press, (server, player, handler, buffer, sender) =>
        {
            int buttons = buffer.ReadByte();
            bool isPressed = buffer.ReadBoolean();
            ItemInstance controller = buffer.ReadBoolean()
                ? FindLectern(player, buffer.ReadBlockPos())?.Controller ?? ItemInstance.Empty
                : LinkedControllerItem.FindHeld(player);
            if (!controller.IsEmpty() && !(player.IsSpectator() && isPressed))
                ControllerSignals.Press(player, controller, buttons, isPressed);
        });
        ServerPlayNetworking.RegisterGlobalReceiver(Bind, (server, player, handler, buffer, sender) =>
            BindButton(player, buffer.ReadByte(), buffer.ReadBlockPos()));
        ServerPlayNetworking.RegisterGlobalReceiver(Leave, (server, player, handler, buffer, sender) =>
            FindLectern(player, buffer.ReadBlockPos())?.StopUsing());
    }

    internal static PacketByteBuf WritePress(int buttons, bool isPressed, BlockPos? lectern)
    {
        PacketByteBuf buffer = PacketByteBufs.Create().WriteByte(buttons).WriteBoolean(isPressed)
            .WriteBoolean(lectern != null);
        return lectern is { } pos ? buffer.WriteBlockPos(pos) : buffer;
    }

    internal static PacketByteBuf WriteBind(int button, BlockPos link)
    {
        return PacketByteBufs.Create().WriteByte(button).WriteBlockPos(link);
    }

    private static LecternControllerBlockEntity FindLectern(ServerPlayer player, BlockPos pos)
    {
        return player.Level.HasChunkAt(pos) &&
               player.Level.GetBlockEntity(pos) is LecternControllerBlockEntity lectern && lectern.IsUsedBy(player)
            ? lectern
            : null;
    }

    private static void BindButton(ServerPlayer player, int button, BlockPos pos)
    {
        ItemInstance controller = LinkedControllerItem.FindHeld(player);
        if (button < 0 || button >= MoveButtons.Count || controller.IsEmpty() || player.IsSpectator() ||
            pos.DistSqr(player.X, player.Y, player.Z) > BindReach * BindReach || !player.Level.HasChunkAt(pos) ||
            player.Level.GetBlockEntity(pos) is not RedstoneLinkBlockEntity link)
            return;
        LinkedControllerItem.Bind(controller, button, link.Frequencies);
    }
}
