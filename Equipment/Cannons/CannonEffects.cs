using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Machines;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Server.Players;
using ConsolesForever.Sounds;

namespace ArcCreate.Equipment.Cannons;

internal static class CannonEffects
{
    private const float HitVolume = 0.75f;
    private const float FramePitch = 0.75f;
    private const float VinePitch = 1.25f;
    private const double CrumbShare = 0.1;
    private const double CrumbSpread = 0.025;
    private const double AirShare = 2.0;
    private const double AirSpread = 0.5;
    private const int Puffs = 2;

    private static readonly int[] s_puff = { 1000, 250 };

    internal static Identifier Shot { get; } = new(CreateMod.Id, "cannon_shot");

    internal static void ThrowCrumb(Level level, ItemInstance stack, Vector3d from, Vector3d motion, double spread)
    {
        Vector3d thrown = Scatter(level, motion, spread);
        ItemCrumbs.Throw(level, stack, Vec3.NewTemp(from.X, from.Y, from.Z),
            Vec3.NewTemp(thrown.X, thrown.Y, thrown.Z));
    }

    internal static void PlayHit(Level level, BlockPos pos)
    {
        level.PlaySound(null, pos, SoundEvents.ItemframeBreak, SoundSource.Players, HitVolume, FramePitch,
            EquipmentSounds.Range);
        level.PlaySound(null, pos, SoundType.WeepingVines.BreakSound, SoundSource.Players, HitVolume, VinePitch,
            EquipmentSounds.Range);
    }

    internal static void PlayShot(Player player, Vector3d from, Vector3d look, ItemInstance ammo, float pitch)
    {
        player.Level.PlaySound(null, from.X, from.Y, from.Z, CreateCannons.ShotSound, SoundSource.Players, 1.0f, pitch,
            EquipmentSounds.Range);
        foreach (ServerPlayer watcher in PlayerLookup.Tracking(player))
            if (watcher != player)
                Send(watcher, from, look, ammo);
        if (player is ServerPlayer { Connection: not null } shooter)
            Send(shooter, from, look, ammo);
    }

    internal static void ShowShot(Level level, PacketByteBuf buffer)
    {
        var from = new Vector3d(buffer.ReadDouble(), buffer.ReadDouble(), buffer.ReadDouble());
        var look = new Vector3d(buffer.ReadDouble(), buffer.ReadDouble(), buffer.ReadDouble());
        ItemInstance ammo = buffer.ReadItemStack();
        for (int i = 0; i < Puffs; i++)
        {
            ThrowCrumb(level, ammo, from, look * CrumbShare, CrumbSpread);
            Vector3d air = Scatter(level, look * AirShare, AirSpread);
            level.AddParticle(CreateMod.ChuteAir, from.X, from.Y, from.Z, air.X, air.Y, air.Z, s_puff);
        }
    }

    private static void Send(ServerPlayer player, Vector3d from, Vector3d look, ItemInstance ammo)
    {
        ServerPlayNetworking.Send(player, Shot,
            PacketByteBufs.Create().WriteDouble(from.X).WriteDouble(from.Y).WriteDouble(from.Z).WriteDouble(look.X)
                .WriteDouble(look.Y).WriteDouble(look.Z).WriteItemStack(ammo));
    }

    private static Vector3d Scatter(Level level, Vector3d motion, double spread)
    {
        return motion + new Vector3d(Shake(level, spread), Shake(level, spread), Shake(level, spread));
    }

    private static double Shake(Level level, double spread) => (level.Random.NextFloat() - 0.5) * 2.0 * spread;
}
