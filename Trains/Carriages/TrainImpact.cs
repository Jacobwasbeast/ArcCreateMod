using System;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Breaking;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Settings.Server;
using ArcCreate.Trains.Driving;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Players;
using ConsolesForever.Sounds;

namespace ArcCreate.Trains.Carriages;

internal static class TrainImpact
{
    private const double LeastSpeed = 0.35;
    private const double MonsterFactor = 2.0;
    private const double DamagePerSpeed = 16.0;
    private const double PushPerSpeed = 4.0;
    private const double Lift = 0.25;
    private const double StrongestPush = 3.0;
    private const int MostDamage = 128;
    private const double Reach = 4.0;
    private const float Pitch = 0.75f;
    private const float SoundRange = 16.0f;

    internal static Identifier Struck { get; } = new(CreateMod.Id, "train_struck");

    internal static Action<Player, CarriageEntity, int> Report { get; set; } = (player, body, damage) => { };

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Struck, (server, player, handler, buffer, sender) =>
            Receive(player, buffer.ReadVarInt(), buffer.ReadVarInt()));
    }

    internal static Vector3d Strike(CarriageEntity body, Entity entity, Vector3d motion, Vector3d ridden)
    {
        Vector3d carried = body.Moved - ridden;
        Vector3d difference = carried - new Vector3d(entity.Xd, entity.Yd, entity.Zd);
        double speed = difference.Length;
        if (!TrainSettings.HurtsMobs.IsOn || !entity.OnGround || entity is ItemEntity ||
            body.IsTouching(entity) || body.IsSparing || speed <= LeastSpeed ||
            carried.Length <= LeastSpeed || entity is Player { Abilities.Invulnerable: true })
            return motion;
        double damage = entity is IEnemy ? speed * MonsterFactor : speed;
        if (entity is Player { Level.IsClientSide: true } player)
            Report(player, body, (int)(damage * DamagePerSpeed));
        else
            Hurt(body, entity, (int)(damage * DamagePerSpeed));
        Vector3d push = (carried with { Y = 0.0 }).Normalize() + new Vector3d(0.0, Lift, 0.0);
        Vector3d thrown = motion + push * (damage * PushPerSpeed) + difference;
        return thrown.Length > StrongestPush ? thrown.Normalize() * StrongestPush : thrown;
    }

    private static void Receive(ServerPlayer player, int id, int damage)
    {
        if (player.IsAlive() && !player.Abilities.Invulnerable &&
            player.Level.GetEntity(id) is CarriageEntity { Removed: false } body &&
            body.BoundingBox.Grow(Reach).Intersects(player.BoundingBox))
            Hurt(body, player, Math.Clamp(damage, 0, MostDamage));
    }

    private static void Hurt(CarriageEntity body, Entity entity, int damage)
    {
        if (body.Carriage is not { Train: var train })
            return;
        entity.Hurt(MachineDamage.Train(train.ShownName), damage);
        entity.Level.PlaySound(null, new BlockPos(entity), SoundEvents.PlayerAttackCrit, SoundSource.Neutral, 1.0f,
            Pitch, SoundRange);
        if (!entity.IsAlive() && entity is LivingEntity)
            TrainDrivers.AwardRoadkill(train);
    }
}
