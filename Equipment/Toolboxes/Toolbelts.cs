using System.Collections.Generic;
using Arc.Api.Attachments;
using Arc.Api.Event.Lifecycle;
using Arc.Api.Util;
using ArcCreate.Settings.Server;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Server;
using ConsolesForever.Server.Players;

namespace ArcCreate.Equipment.Toolboxes;

internal static class Toolbelts
{
    private const int CheckInterval = 20;
    private const int ChunkBits = 4;

    private static AttachmentType<Toolbelt> s_type;

    internal static void Register()
    {
        s_type = AttachmentRegistry.Create<Toolbelt>(new Identifier(CreateMod.Id, "toolbelt"))
            .Persistent((tag, belt) => belt.Save(tag), Toolbelt.Load)
            .Synced((buffer, belt) => belt.Write(buffer), Toolbelt.Read, AttachmentAudience.Owner).Register();
        ServerTickEvents.EndServerTick.Register(Tick);
    }

    internal static Toolbelt Of(Player player) => player.Attachments().Get(s_type);

    internal static ToolbeltLink FindLink(Player player, int hotbarSlot) => Of(player)?[hotbarSlot];

    internal static bool IsNear(Player player, BlockPos pos)
    {
        int range = EquipmentSettings.ToolboxRange.Value;
        return GetDistance(player, pos) < range * range;
    }

    internal static void Publish(Player player, Toolbelt belt)
    {
        if (belt.IsEmpty)
            player.Attachments().Remove(s_type);
        else
            player.Attachments().Set(s_type, belt);
    }

    internal static void Link(Player player, int hotbarSlot, ToolbeltLink link)
    {
        Toolbelt belt = Of(player) ?? new Toolbelt();
        belt[hotbarSlot] = link;
        Publish(player, belt);
    }

    internal static void Unlink(Player player, int hotbarSlot, bool keepsItems)
    {
        if (Of(player) is not { } belt || belt[hotbarSlot] is not { } link)
            return;
        belt[hotbarSlot] = null;
        Publish(player, belt);
        if (player.Level.HasChunkAt(link.Pos) &&
            player.Level.GetBlockEntity(link.Pos) is ToolboxBlockEntity toolbox)
            toolbox.Disconnect(player, link.Compartment, hotbarSlot, keepsItems || !IsNear(player, link.Pos));
    }

    internal static void FindNearby(Player player, List<ToolboxBlockEntity> found, int most)
    {
        found.Clear();
        int range = EquipmentSettings.ToolboxRange.Value;
        BlockPos middle = new(player.X, player.Y, player.Z);
        for (int x = middle.X - range >> ChunkBits; x <= middle.X + range >> ChunkBits; x++)
            for (int z = middle.Z - range >> ChunkBits; z <= middle.Z + range >> ChunkBits; z++)
                FindIn(player, new BlockPos(x << ChunkBits, middle.Y, z << ChunkBits), found);
        found.Sort((first, second) => GetDistance(player, first.Pos).CompareTo(GetDistance(player, second.Pos)));
        if (found.Count > most)
            found.RemoveRange(most, found.Count - most);
    }

    private static void FindIn(Player player, BlockPos inChunk, List<ToolboxBlockEntity> found)
    {
        if (!player.Level.HasChunkAt(inChunk))
            return;
        foreach (var entry in player.Level.GetChunkAt(inChunk).BlockEntityMap)
            if (entry.Value is ToolboxBlockEntity toolbox && !toolbox.IsRemoved() && IsNear(player, entry.Key))
                found.Add(toolbox);
    }

    private static double GetDistance(Player player, BlockPos pos)
    {
        double x = player.X - (pos.X + 0.5);
        double y = player.Y - pos.Y;
        double z = player.Z - (pos.Z + 0.5);
        return x * x + y * y + z * z;
    }

    private static void Tick(MinecraftServer server)
    {
        if (server.TickCount % CheckInterval != 0)
            return;
        foreach (ServerPlayer player in server.Players.Players)
            if (Of(player) is { } belt)
                Check(player, belt);
    }

    private static void Check(ServerPlayer player, Toolbelt belt)
    {
        bool isChanged = false;
        for (int i = 0; i < Toolbelt.Slots; i++)
        {
            if (belt[i] is not { } link || !player.Level.HasChunkAt(link.Pos))
                continue;
            if (player.Level.GetBlockEntity(link.Pos) is ToolboxBlockEntity toolbox)
            {
                toolbox.Connect(player, link.Compartment, i);
                continue;
            }

            belt[i] = null;
            isChanged = true;
        }

        if (isChanged)
            Publish(player, belt);
    }
}
