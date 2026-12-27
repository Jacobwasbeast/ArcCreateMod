using System.Collections.Generic;
using Arc.Api.Attachments;
using Arc.Api.Event.Lifecycle;
using Arc.Api.Util;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server;
using ConsolesForever.Server.Players;

namespace ArcCreate.ChainConveyors;

internal static class ChainRiders
{
    private const int HoldTicks = 20;

    private static readonly Dictionary<ServerPlayer, int> s_ends = new();
    private static readonly List<ServerPlayer> s_dropped = new();
    private static AttachmentType<bool> s_hanging;
    private static int s_ticks;

    internal static void Register()
    {
        s_hanging = AttachmentRegistry.Create<bool>(new Identifier(CreateMod.Id, "hanging"))
            .Synced((buffer, hanging) => buffer.WriteBoolean(hanging), buffer => buffer.ReadBoolean()).Register();
        ServerTickEvents.EndServerTick.Register(Tick);
        ServerLifecycleEvents.ServerStopped.Register(server => s_ends.Clear());
    }

    internal static bool IsHanging(Player player) => player.Attachments().Get(s_hanging);

    internal static void Hold(ServerPlayer player, bool holds)
    {
        player.FallDistance = 0.0f;
        player.Connection.AboveGroundTickCount = 0;
        player.Connection.AboveGroundVehicleTickCount = 0;
        if (!holds)
        {
            LetGo(player);
            return;
        }

        if (!s_ends.ContainsKey(player))
            player.Attachments().Set(s_hanging, true);
        s_ends[player] = s_ticks + HoldTicks;
    }

    private static void LetGo(ServerPlayer player)
    {
        if (s_ends.Remove(player))
            player.Attachments().Remove(s_hanging);
    }

    private static void Tick(MinecraftServer server)
    {
        s_ticks++;
        if (s_ends.Count == 0)
            return;
        foreach (KeyValuePair<ServerPlayer, int> rider in s_ends)
            if (rider.Value <= s_ticks)
                s_dropped.Add(rider.Key);
        foreach (ServerPlayer player in s_dropped)
            LetGo(player);
        s_dropped.Clear();
    }
}
