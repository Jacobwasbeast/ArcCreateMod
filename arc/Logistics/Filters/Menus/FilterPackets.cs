using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Logistics.Filters.Attributes;

namespace ArcCreate.Logistics.Filters.Menus;

internal static class FilterPackets
{
    internal static Identifier Choice { get; } = new(CreateMod.Id, "filter_attribute");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Choice, (server, player, handler, buffer, sender) =>
        {
            if (player.ContainerMenu is AttributeFilterMenu menu && menu.ContainerId == buffer.ReadVarInt() &&
                AttributeKinds.Read(buffer.ReadString(), buffer.ReadString()) is { } attribute)
                menu.Add(new AttributeChoice(attribute, buffer.ReadBoolean()));
        });
    }

    internal static PacketByteBuf Write(AttributeFilterMenu menu, AttributeChoice choice)
    {
        return PacketByteBufs.Create().WriteVarInt(menu.ContainerId).WriteString(choice.Attribute.Kind.Id)
            .WriteString(choice.Attribute.Value).WriteBoolean(choice.IsOpposite);
    }
}
