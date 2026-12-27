using System;
using ArcCreate.Contraptions.Actors;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Contraptions.GameActors;

internal sealed class CampfireActor : ActorBehaviour
{
    private const float SmokeChance = 0.11f;
    private const int LeastSmoke = 2;
    private const double Spread = 1.0 / 3.0;
    private const double Rise = 0.07;

    public override void Tick(ActorContext context)
    {
        if (!context.Level.IsClientSide || context.Position is not { } position ||
            !context.State.GetValue(CampfireBlock.Lit))
            return;
        Random random = context.Level.Random;
        if (random.NextFloat() >= SmokeChance)
            return;
        ParticleTypeId type = context.State.GetValue(CampfireBlock.SignalFire)
            ? ParticleTypeId.CampfireSignalSmoke
            : ParticleTypeId.CampfireCosySmoke;
        for (int i = 0; i < random.NextInt(LeastSmoke) + LeastSmoke; i++)
            context.Level.AddAlwaysVisibleParticle(type, position.X + Scatter(random),
                position.Y + random.NextDouble() + random.NextDouble(), position.Z + Scatter(random), 0.0, Rise, 0.0,
                Array.Empty<int>());
    }

    private static double Scatter(Random random) => random.NextDouble() * (random.NextBoolean() ? Spread : -Spread);
}
