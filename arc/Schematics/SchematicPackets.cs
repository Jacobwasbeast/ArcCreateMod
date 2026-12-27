using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Schematics.Blueprints;
using ArcCreate.Schematics.Files;
using ArcCreate.Schematics.Printing;
using ArcCreate.Schematics.Templates;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Server.Players;

namespace ArcCreate.Schematics;

internal static class SchematicPackets
{
    internal static Identifier Request { get; } = new(CreateMod.Id, "schematic_request");
    internal static Identifier Piece { get; } = new(CreateMod.Id, "schematic_piece");
    internal static Identifier Placement { get; } = new(CreateMod.Id, "schematic_placement");
    internal static Identifier Print { get; } = new(CreateMod.Id, "schematic_print");
    internal static Identifier Convert { get; } = new(CreateMod.Id, "schematic_convert");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Request, (server, player, handler, buffer, sender) =>
        {
            if (Blueprint.Read(player.GetMainHandItem()) is { } held)
                ServerSchematics.Send(player, held.Key);
        });
        ServerPlayNetworking.RegisterGlobalReceiver(Placement,
            (server, player, handler, buffer, sender) => Place(player, buffer));
        ServerPlayNetworking.RegisterGlobalReceiver(Print, (server, player, handler, buffer, sender) =>
        {
            ItemInstance held = player.GetMainHandItem();
            if (player.Abilities.Instabuild && Blueprint.Read(held) is { IsDeployed: true } blueprint)
                PrintJobs.Start(player.Level, blueprint);
        });
        ServerPlayNetworking.RegisterGlobalReceiver(Convert, (server, player, handler, buffer, sender) =>
            CaptureJobs.Start(player, buffer.ReadString(SchematicLimits.LongestName), buffer.ReadBlockPos(),
                buffer.ReadBlockPos()));
    }

    internal static PacketByteBuf WritePlacement(int slot, SchematicPlacement placement, bool isDeployed)
    {
        return PacketByteBufs.Create().WriteVarInt(slot).WriteBoolean(isDeployed).WriteBlockPos(placement.Anchor)
            .WriteByte(Blueprint.GetIndex(placement.Rotation)).WriteByte(Blueprint.GetIndex(placement.Mirror));
    }

    private static void Place(ServerPlayer player, PacketByteBuf buffer)
    {
        int slot = buffer.ReadVarInt();
        bool isDeployed = buffer.ReadBoolean();
        BlockPos anchor = buffer.ReadBlockPos();
        var placement = new SchematicPlacement(anchor, Blueprint.GetRotation(buffer.ReadByte()),
            Blueprint.GetMirror(buffer.ReadByte()));
        if (slot < 0 || slot >= player.Inventory.GetContainerSize())
            return;
        ItemInstance stack = player.Inventory.GetItem((uint)slot);
        if (Blueprint.Read(stack) is { } blueprint)
            (blueprint with { Placement = placement, IsDeployed = isDeployed }).Write(stack);
    }
}
