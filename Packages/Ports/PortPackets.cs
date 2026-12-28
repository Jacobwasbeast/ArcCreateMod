using Arc.Api.ScreenHandler;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Settings;
using ArcCreate.Settings.Server;
using ConsolesForever.Core;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Players;

namespace ArcCreate.Packages.Ports;

internal static class PortPackets
{
    private const double Leeway = 2.0;

    internal static Identifier Ask { get; } = new(CreateMod.Id, "port_ask");
    internal static Identifier Target { get; } = new(CreateMod.Id, "port_target");
    internal static Identifier Settings { get; } = new(CreateMod.Id, "port_settings");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Target, (server, player, handler, buffer, sender) =>
        {
            BlockPos pos = buffer.ReadBlockPos();
            if (FindPort(player, pos) is { } port && PortTargets.Load(buffer.ReadNbt()) is { } target)
                Aim(player, port, target);
        });
        ServerPlayNetworking.RegisterGlobalReceiver(Settings, (server, player, handler, buffer, sender) =>
        {
            BlockPos pos = buffer.ReadBlockPos();
            string address = buffer.ReadString(PackageAddress.Longest);
            bool acceptsBoxes = buffer.ReadBoolean();
            FindPort(player, pos)?.Configure(address, acceptsBoxes);
        });
    }

    internal static void AskForTarget(ServerPlayer player, BlockPos port)
    {
        ServerPlayNetworking.Send(player, Ask, PacketByteBufs.Create().WriteBlockPos(port));
    }

    internal static PacketByteBuf WriteTarget(BlockPos port, PortTarget target)
    {
        return PacketByteBufs.Create().WriteBlockPos(port).WriteNbt(target.Save(new CompoundTag()));
    }

    internal static PacketByteBuf WriteSettings(BlockPos port, string address, bool acceptsBoxes)
    {
        return PacketByteBufs.Create().WriteBlockPos(port).WriteString(address).WriteBoolean(acceptsBoxes);
    }

    private static PortBlockEntity FindPort(ServerPlayer player, BlockPos pos)
    {
        return SettingRights.MayChange(player, pos) ? player.Level.GetBlockEntity(pos) as PortBlockEntity : null;
    }

    private static void Aim(ServerPlayer player, PortBlockEntity port, PortTarget target)
    {
        if (!target.Fits(port) || target.FindPoint(port) is not { } point ||
            (point - PortRules.GetFoot(port.Pos)).Length > LogisticsSettings.PortRange.Value + Leeway)
            return;
        port.Aim(target);
        player.OpenHandledScreen(new PortMenuOpening(port));
    }
}
