using System;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Running;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Rendering.Trains;

internal sealed class CarriageEffects
{
    private const double Range = 64.0;
    private const double MovingSpeed = 0.01;
    private const double StillSpeed = 0.002;
    private const float SparkSpeed = 1.0f / 8.0f;
    private const float BrakeSpeed = 1.0f / 6.0f;
    private const float BrakeShare = 1.15f;
    private const double BrakeSlack = 1.0 + 1.0 / 512.0;
    private const int ReleaseTicks = 20;
    private const int DrySteamTicks = 10;
    private const int SteamChance = 4;
    private const float SmokeChance = 1.0f / 20.0f;
    private const double SmokeSpread = 1.5;

    private readonly MovingTrain _train;
    private readonly Carriage _carriage;
    private readonly PortalShimmer _shimmer;
    private readonly ChasedValue _brakes = new(0.25f, 0.625f);
    private readonly Vector3d _smoke;
    private bool _hasArrived = true;
    private int _steamTicks;
    private double _lastSpeed;

    internal CarriageEffects(MovingTrain train, Carriage carriage)
    {
        _train = train;
        _carriage = carriage;
        _shimmer = new PortalShimmer();
        _smoke = new Vector3d(Spread(), Spread() / 4.0, Spread());
    }

    internal void Tick()
    {
        foreach (CarriagePresence presence in _carriage.Presences)
        {
            if (presence is not { Body: { } body, IsPlaced: true, Place: { } place } || !IsNear(body.Level, place))
                continue;
            RunWheels(presence, body);
            if (_train.Train.IsDerailed && body.Level.Random.NextFloat() < SmokeChance)
                body.Level.AddParticle(ParticleType.ParticleCampfireCosySmoke, place.X + _smoke.X, place.Y + _smoke.Y,
                    place.Z + _smoke.Z, 0.0, 0.04, 0.0, Array.Empty<int>());
            _shimmer.Tick(presence, body);
        }
    }

    private void RunWheels(CarriagePresence presence, CarriageEntity body)
    {
        double speed = body.Moved.Length;
        if (speed > MovingSpeed)
            _hasArrived = false;
        _hasArrived |= body.Contraption.IsStalled;
        if (speed >= StillSpeed)
            _steamTicks = 0;
        else if (!_hasArrived)
        {
            _hasArrived = true;
            _steamTicks = (int)(ReleaseTicks * _train.PressureShare);
        }

        if (_steamTicks > 0)
            _steamTicks--;
        _brakes.Chase(_lastSpeed > speed * BrakeSlack ? 1.0f : 0.0f);
        _lastSpeed = speed;
        float share = speed < SparkSpeed ? 0.0f : SparkSpeed;
        if (speed > BrakeSpeed)
            share = Math.Max(share, _brakes.Value * BrakeShare);
        bool isSpark = _steamTicks is 0 or > DrySteamTicks;
        if (isSpark && share <= 0.0f)
            return;
        if (presence.LeadingAnchor is { } leading)
            RunBogey(_carriage.LeadingBogey, body, leading, share, isSpark);
        if (_carriage.HasTwoBogeys && presence.TrailingAnchor is { } trailing)
            RunBogey(_carriage.TrailingBogey, body, trailing, share, isSpark);
    }

    private static void RunBogey(TrainBogey bogey, CarriageEntity body, Vector3d place, float share, bool isSpark)
    {
        Random random = body.Level.Random;
        for (int side = -1; side <= 1; side += 2)
        {
            if (!IsLucky(random, share, isSpark))
                continue;
            for (int wheel = -1; wheel <= 1; wheel += 2)
                if (IsLucky(random, share, isSpark))
                    Emit(bogey, body, place, side, wheel, isSpark);
        }
    }

    private static bool IsLucky(Random random, float share, bool isSpark)
    {
        return random.NextFloat() <= share || !isSpark && random.NextInt(SteamChance) != 0;
    }

    private static void Emit(TrainBogey bogey, CarriageEntity body, Vector3d place, int side, int wheel, bool isSpark)
    {
        Vector3d from = place + Turn(bogey, new Vector3d(side * 1.15, isSpark ? -0.6 : 0.32, wheel));
        Vector3d towards = Turn(bogey, new Vector3d(side * (isSpark ? 0.5 : 0.25), isSpark ? 0.49 : -0.29, 0.0)) +
                           body.Moved * 0.75;
        body.Level.AddParticle(isSpark ? ParticleType.ParticleCrit : ParticleType.ParticleExplode, from.X, from.Y,
            from.Z, towards.X, towards.Y, towards.Z, Array.Empty<int>());
    }

    private static Vector3d Turn(TrainBogey bogey, Vector3d offset)
    {
        return offset.Rotate(bogey.GetPitch(1.0f), DirectionAxis.X).Rotate(bogey.GetYaw(1.0f), DirectionAxis.Y);
    }

    private static bool IsNear(Level level, Vector3d place)
    {
        foreach (MultiplayerLocalPlayer player in Minecraft.GetInstance().LocalPlayers)
            if (player?.Level == level && player.DistanceToSqr(place.X, place.Y, place.Z) < Range * Range)
                return true;
        return false;
    }

    private static double Spread() => (System.Random.Shared.NextDouble() * 2.0 - 1.0) * SmokeSpread;
}
