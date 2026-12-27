using Arc.Api.Networking;
using Arc.Api.Util;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Server.Players;

namespace ArcCreate.Notices;

internal static class PlayerNotice
{
    internal static Identifier Channel { get; } = new(CreateMod.Id, "notice");

    internal static void Tell(Player player, string key) => Tell(player, key, ItemInstance.Empty);

    internal static void Tell(Player player, string key, ItemInstance subject)
    {
        if (player is ServerPlayer { Connection: not null } receiver)
            ServerPlayNetworking.Send(receiver, Channel,
                PacketByteBufs.Create().WriteString(key).WriteItemStack(subject));
    }
}
