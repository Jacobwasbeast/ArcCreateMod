using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Equipment.Gadgets;
using ArcCreate.Settings;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Server.Players;

namespace ArcCreate.Equipment.Worldshaping;

internal static class ShaperChannel
{
    internal static Identifier Settings { get; } = new(CreateMod.Id, "worldshaper");
    internal static Identifier Beam { get; } = new(CreateMod.Id, "worldshaper_beam");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Settings, (server, player, handler, buffer, sender) =>
        {
            ItemInstance shaper = player.GetItemInHand((InteractionHand)buffer.ReadVarInt());
            ShaperSettings settings = ShaperSettings.Read(buffer);
            if (shaper.GetItem() == WorldshaperItem.Shaper && SettingRights.MayChange(player))
                settings.Save(shaper);
        });
    }

    internal static PacketByteBuf Write(InteractionHand hand, ShaperSettings settings)
    {
        PacketByteBuf buffer = PacketByteBufs.Create().WriteVarInt((int)hand);
        settings.Write(buffer);
        return buffer;
    }

    internal static void ShowBeam(Player player, InteractionHand hand, Vector3d from, Vector3d to)
    {
        foreach (ServerPlayer watcher in PlayerLookup.Tracking(player))
            if (watcher != player)
                Send(watcher, hand, from, to);
        if (player is not ServerPlayer { Connection: not null } shaper)
            return;
        Send(shaper, hand, from, to);
        GadgetUse.Kick(player, hand);
    }

    private static void Send(ServerPlayer player, InteractionHand hand, Vector3d from, Vector3d to)
    {
        ServerPlayNetworking.Send(player, Beam,
            PacketByteBufs.Create().WriteVarInt((int)hand).WriteDouble(from.X).WriteDouble(from.Y).WriteDouble(from.Z)
                .WriteDouble(to.X).WriteDouble(to.Y).WriteDouble(to.Z));
    }
}
