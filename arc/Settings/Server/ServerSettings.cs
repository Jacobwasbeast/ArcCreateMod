using System.Collections.Generic;
using Arc.Api.Configuration;
using Arc.Api.Event.Lifecycle;
using Arc.Api.Networking;
using Arc.Api.Util;
using ConsolesForever.Server;
using ConsolesForever.Server.Players;

namespace ArcCreate.Settings.Server;

internal static class ServerSettings
{
    private static readonly List<IServerSetting> s_all = new();

    internal static Identifier Channel { get; } = new(CreateMod.Id, "server_settings");

    internal static int Revision { get; private set; }

    internal static void Register()
    {
        s_all.AddRange(KineticSettings.All);
        s_all.AddRange(ContraptionSettings.All);
        s_all.AddRange(FluidSettings.All);
        s_all.AddRange(LogisticsSettings.All);
        s_all.AddRange(EquipmentSettings.All);
        s_all.AddRange(SchematicSettings.All);
        s_all.AddRange(TrainSettings.All);
        s_all.AddRange(RecipeSettings.All);
        s_all.AddRange(TerrainSettings.All);
        s_all.AddRange(StressSettings.FindAll());
        ServerLifecycleEvents.ServerStarting.Register(Load);
        ServerPlayConnectionEvents.Join.Register((handler, sender, server) => Send(handler.Player));
    }

    internal static void Read(PacketByteBuf buffer)
    {
        foreach (IServerSetting setting in s_all)
            setting.Read(buffer);
        Revision++;
    }

    private static void Load(MinecraftServer server)
    {
        ModSettings file = ModSettings.ForServer(CreateMod.Id, server);
        bool isIncomplete = false;
        foreach (IServerSetting setting in s_all)
            isIncomplete |= setting.Load(file);
        Revision++;
        if (isIncomplete)
            file.Save();
    }

    private static void Send(ServerPlayer player)
    {
        PacketByteBuf buffer = PacketByteBufs.Create();
        foreach (IServerSetting setting in s_all)
            setting.Write(buffer);
        ServerPlayNetworking.Send(player, Channel, buffer);
    }
}
