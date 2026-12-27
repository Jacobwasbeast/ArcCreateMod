using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Schematics.Cannon;

internal static class CannonSmoke
{
    private const int Puffs = 10;
    private const double Speed = 0.01;
    private const double Backwards = 40.0;

    internal static void Puff(Level level, BlockPos cannon, BlockPos target)
    {
        Vec3 muzzle = new FlightPath(cannon, target).Muzzle;
        double xd = (muzzle.X - cannon.X - 0.5) * Speed;
        double yd = (muzzle.Y - cannon.Y - 0.5) * Speed;
        double zd = (muzzle.Z - cannon.Z - 0.5) * Speed;
        for (int i = 0; i < Puffs; i++)
            level.AddParticle(ParticleType.ParticleCloud,
                muzzle.X - 0.5 + level.Random.NextFloat() - xd * Backwards,
                muzzle.Y - 0.5 + level.Random.NextFloat() - yd * Backwards,
                muzzle.Z - 0.5 + level.Random.NextFloat() - zd * Backwards, xd, yd, zd, null);
    }
}
