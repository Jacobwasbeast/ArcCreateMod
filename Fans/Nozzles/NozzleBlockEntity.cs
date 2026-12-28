using System;
using System.Collections.Generic;
using Arc.Api.Util;
using ArcCreate.Worlds;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Server.Players;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Fans.Nozzles;

public sealed class NozzleBlockEntity : BlockEntity, ITickable
{
    private const int SearchInterval = 5;
    private const int MostHeld = 256;
    private const int MostPuffs = 10;
    private const double NearestPull = 1.5;
    private const double ItemPush = 1.0 / 128.0;
    private const double Push = 1.0 / 32.0;
    private const float BurstPower = 2.0f;
    private const float PuffIn = 0.025f;
    private const float FastestPuff = 0.5f;

    private readonly List<Entity> _found = new();
    private readonly List<Entity> _moved = new();
    private int _untilSearch;

    private Vec3 Centre => Vec3.NewTemp(Pos.X + 0.5, Pos.Y + 0.5, Pos.Z + 0.5);

    public override ulong GetType() => CreateNozzles.NozzleType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new NozzleBlockEntity();
        Clone(copy);
        return copy;
    }

    public override void Tick()
    {
        Direction back = NozzleBlock.FacingOf(Level.GetBlockState(Pos)).GetOpposite();
        if (Level.GetBlockEntity(Pos.Relative(back)) is not FanBlockEntity { Speed: not 0.0f } fan)
        {
            _moved.Clear();
            return;
        }

        float range = fan.FreeReach;
        bool isPushing = fan.IsPushing;
        if (Level.IsClientSide)
            Puff(range, isPushing);
        if (_untilSearch-- <= 0)
        {
            _untilSearch = SearchInterval;
            Search(range);
            if (!isPushing && _moved.Count > MostHeld && !Level.IsClientSide)
                Burst();
        }

        foreach (Entity entity in _moved)
            if (IsReached(entity, range))
                Move(entity, range, isPushing);
    }

    private static bool IsOwn(Entity entity) => entity is Player == entity.Level.IsClientSide;

    private bool IsReached(Entity entity, float range)
    {
        return entity.IsAlive() && !entity.IsSneaking() && GetDistance(entity) <= range &&
               entity is not Player { Abilities: { Flying: true, Instabuild: true } };
    }

    private double GetDistance(Entity entity) => Math.Sqrt(entity.DistanceToSqr(Pos.X + 0.5, Pos.Y + 0.5, Pos.Z + 0.5));

    private void Search(float range)
    {
        _found.Clear();
        _moved.Clear();
        double half = range / 2.0;
        Vec3 centre = Centre;
        Level.GetEntities(null, AABB.NewTemp(centre.X - half, centre.Y - half, centre.Z - half, centre.X + half,
            centre.Y + half, centre.Z + half), _found);
        foreach (Entity entity in _found)
            if (IsReached(entity, range) &&
                Sight.Reaches(Level, Vec3.NewTemp(entity.X, entity.Y, entity.Z), Pos))
                _moved.Add(entity);
    }

    private void Move(Entity entity, float range, bool isPushing)
    {
        double distance = GetDistance(entity);
        entity.FallDistance = 0.0f;
        if (entity is ServerPlayer { Connection: not null } player)
            player.Connection.AboveGroundTickCount = 0;
        if (!IsOwn(entity) || distance == 0.0 || !isPushing && distance < NearestPull)
            return;
        double push = (range - distance) * (isPushing ? 1.0 : -1.0) * (entity is ItemEntity ? ItemPush : Push) /
                      distance;
        entity.Xd += (entity.X - Pos.X - 0.5) * push;
        entity.Yd += (entity.Y - Pos.Y - 0.5) * push;
        entity.Zd += (entity.Z - Pos.Z - 0.5) * push;
        entity.HurtMarked = true;
    }

    private void Burst()
    {
        Vec3 centre = Centre;
        Level.Explode(null, centre.X, centre.Y, centre.Z, BurstPower, false, false, false, false, false, 1.0f);
        foreach (Entity entity in _moved)
            if (entity is not Player)
                entity.Remove();
        _moved.Clear();
    }

    private void Puff(float range, bool isPushing)
    {
        Random random = Level.Random;
        if (random.NextInt(Math.Clamp((int)(FanBlockEntity.LongestPush - range), 1, MostPuffs)) != 0)
            return;
        float spread = isPushing ? 1.0f : range / 2.0f;
        float x = (random.NextFloat() * 2.0f - 1.0f) * spread;
        float y = (random.NextFloat() * 2.0f - 1.0f) * spread;
        float z = (random.NextFloat() * 2.0f - 1.0f) * spread;
        float length = MathF.Sqrt(x * x + y * y + z * z);
        if (length == 0.0f)
            return;
        float speed = isPushing ? Math.Min(range * PuffIn, FastestPuff) : -Math.Min(range, FastestPuff);
        float along = speed / length;
        Level.AddParticle(ParticleType.ParticleExplode, Pos.X + 0.5 + x, Pos.Y + 0.5 + y, Pos.Z + 0.5 + z, x * along,
            y * along, z * along, Array.Empty<int>());
    }
}
