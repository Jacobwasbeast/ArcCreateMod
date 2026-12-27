using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Logistics.Filters.Attributes;
using ArcCreate.Packages;

namespace ArcCreate.Logistics.Filters.Menus;

internal static class FilterPackets
{
    internal static Identifier Choice { get; } = new(CreateMod.Id, "filter_attribute");
    internal static Identifier Address { get; } = new(CreateMod.Id, "filter_address");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Choice, (server, player, handler, buffer, sender) =>
        {
            if (player.ContainerMenu is AttributeFilterMenu menu && menu.ContainerId == buffer.ReadVarInt() &&
                AttributeKinds.Read(buffer.ReadString(), buffer.ReadString()) is { } attribute)
                menu.Add(new AttributeChoice(attribute, buffer.ReadBoolean()));
        });
        ServerPlayNetworking.RegisterGlobalReceiver(Address, (server, player, handler, buffer, sender) =>
        {
            if (player.ContainerMenu is PackageFilterMenu menu && menu.ContainerId == buffer.ReadVarInt())
                menu.Address = buffer.ReadString(PackageAddress.Longest);
        });
    }

    internal static PacketByteBuf Write(PackageFilterMenu menu, string address)
    {
        return PacketByteBufs.Create().WriteVarInt(menu.ContainerId).WriteString(address);
    }

    internal static PacketByteBuf Write(AttributeFilterMenu menu, AttributeChoice choice)
    {
        return PacketByteBufs.Create().WriteVarInt(menu.ContainerId).WriteString(choice.Attribute.Kind.Id)
            .WriteString(choice.Attribute.Value).WriteBoolean(choice.IsOpposite);
    }
}
