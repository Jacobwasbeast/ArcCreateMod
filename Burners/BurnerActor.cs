using System;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Carriages;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Burners;

internal sealed class BurnerActor : ActorBehaviour
{
    private const int SmokeChance = 3;
    private const double SlowestSmokeless = 1.0 / 64.0;
    private const double SmokeSpread = 0.125;
    private const double WatchRange = 64.0;

    public override bool CanBeSwitched => false;

    internal static BurnerHead HeadOf(ActorContext context)
    {
        if (context.Scratch is BurnerHead known)
            return known;
        var head = new BurnerHead();
        context.Scratch = head;
        return head;
    }

    public override void Tick(ActorContext context)
    {
        Level level = context.Level;
        if (!level.IsClientSide || BurnerBlock.HeatOf(context.State) == HeatLevel.None ||
            context.Position is not { } position)
            return;
        Random random = level.Random;
        if (random.NextInt(SmokeChance) == 0 && context.Motion.Length < SlowestSmokeless)
            level.AddParticle(ConsolesForever.Core.ParticleType.ParticleLargeSmoke, position.X + Scatter(random),
                position.Y, position.Z + Scatter(random), 0.0, 0.0, 0.0, Array.Empty<int>());
        if (IsConductor(context) && context.LocalMotion.Length > 0.0)
            HeadOf(context).LookAhead(context.LocalMotion);
        else if (level.GetNearestPlayer(position.X, position.Y, position.Z, WatchRange, false,
                     WatchRange) is { } player)
            HeadOf(context).Watch(context.Contraption.Entity.ReverseRotation(
                new Vector3d(player.X, player.Y, player.Z) - position, 1.0f));
    }

    internal static bool IsConductor(ActorContext context)
    {
        return context.Contraption is CarriageContraption contraption &&
               contraption.Entity is CarriageEntity { IsScheduled: true } &&
               contraption.FindControls(context.Block.Pos).IsAny;
    }

    private static double Scatter(Random random) => (random.NextDouble() - 0.5) * 2.0 * SmokeSpread;
}
