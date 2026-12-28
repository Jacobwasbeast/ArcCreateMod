using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Breaking;

internal static class DroppedItems
{
    private const double Middle = 0.5;
    private const double Spread = 0.125;

    internal static void DropStill(Level level, BlockPos pos, ItemInstance stack)
    {
        Drop(level, new Vec3(Scatter(level, pos.X), Scatter(level, pos.Y), Scatter(level, pos.Z)), stack,
            new Vec3(0.0, 0.0, 0.0));
    }

    internal static void DropLoose(Level level, Vec3 at, ItemInstance stack)
    {
        var entity = new ItemEntity(level, at.X, at.Y, at.Z, stack);
        entity.SetDefaultPickUpDelay();
        level.AddEntity(entity);
    }

    internal static void Drop(Level level, Vec3 at, ItemInstance stack, Vec3 motion)
    {
        var entity = new ItemEntity(level, at.X, at.Y, at.Z, stack);
        entity.SetDefaultPickUpDelay();
        entity.Xd = motion.X;
        entity.Yd = motion.Y;
        entity.Zd = motion.Z;
        level.AddEntity(entity);
    }

    private static double Scatter(Level level, int from)
    {
        return from + Middle + (level.Random.NextFloat() - Middle) * 2.0 * Spread;
    }
}
