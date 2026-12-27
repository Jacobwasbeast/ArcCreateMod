using System;
using Arc.Api.Client.Networking;
using Arc.Api.Networking;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcCreate.Logistics.Ejectors;

internal static class EjectorRide
{
    private const double Reach = 7.0 / 16.0;
    private const float GlidePitch = -35.0f;
    private const double GlideSpeed = 0.75;
    private const float QuarterTurn = 90.0f;

    internal static void Register()
    {
        EjectorInput.IsLocalPlayer = entity => entity is LocalPlayer;
        EjectorInput.SteppedOn = Trigger;
    }

    internal static void Launch(EjectorBlockEntity ejector)
    {
        foreach (LocalPlayer player in Minecraft.GetInstance().LocalPlayers)
            if (player != null && player.Level == ejector.Level && player.IsAlive() && IsOver(player, ejector.Pos))
                Launch(ejector, player);
    }

    private static void Trigger(Entity entity, BlockPos pos)
    {
        if (entity is LocalPlayer player)
            ClientPlayNetworking.Send(player.PacketListener, EjectorPackets.Trigger,
                PacketByteBufs.Create().WriteBlockPos(pos));
    }

    private static bool IsOver(LocalPlayer player, BlockPos pos)
    {
        double halfWidth = player.BbWidth / 2.0;
        return Math.Abs(player.X - pos.X - 0.5) < Reach + halfWidth &&
               Math.Abs(player.Z - pos.Z - 0.5) < Reach + halfWidth && player.Y < pos.Y + 1.0 &&
               player.Y + player.BbHeight > pos.Y;
    }

    private static void Launch(EjectorBlockEntity ejector, LocalPlayer player)
    {
        Direction facing = ejector.Facing;
        player.OnGround = false;
        player.SetPos(ejector.Pos.X + 0.5, ejector.Pos.Y + 1.0, ejector.Pos.Z + 0.5);
        ejector.Arc.Launch(player, facing);
        if (!player.CanGlide())
            return;
        player.XRot = GlidePitch;
        player.YRot = facing.Data2D * QuarterTurn;
        player.Xd *= GlideSpeed;
        player.Yd *= GlideSpeed;
        player.Zd *= GlideSpeed;
        player.SetSharedFlag((int)SharedFlag.FallFlying, true);
        ClientPlayNetworking.Send(player.PacketListener, EjectorPackets.Glide,
            PacketByteBufs.Create().WriteBlockPos(ejector.Pos));
    }
}
