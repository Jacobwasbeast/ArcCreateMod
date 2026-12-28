using Arc.Api.Networking;
using Arc.Api.Util;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Server.Players;

namespace ArcCreate.Notices;

internal static class PlayerNotice
{
    internal static Identifier Channel { get; } = new(CreateMod.Id, "notice");

    internal static void Tell(Player player, string key, params string[] arguments)
    {
        Tell(player, key, ItemInstance.Empty, arguments);
    }

    internal static void Tell(Player player, string key, ItemInstance subject, params string[] arguments)
    {
        if (player is not ServerPlayer { Connection: not null } receiver)
            return;
        PacketByteBuf buffer = PacketByteBufs.Create().WriteString(key).WriteItemStack(subject);
        buffer.WriteByte(arguments.Length);
        foreach (string argument in arguments)
            buffer.WriteString(argument);
        ServerPlayNetworking.Send(receiver, Channel, buffer);
    }
}
