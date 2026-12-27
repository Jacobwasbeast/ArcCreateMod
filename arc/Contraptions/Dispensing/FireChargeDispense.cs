using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Contraptions.Dispensing;

internal sealed class FireChargeDispense : MovedDispense
{
    private const double Scatter = 0.05;

    protected override int SoundEvent => LevelEvent.SoundBlazeFireball;

    protected override ItemInstance Execute(ItemInstance stack, ActorContext context, BlockPos pos, Vector3d facing)
    {
        Random random = context.Level.Random;
        Vector3d from = Vector3d.CentreOf(pos) + facing * MuzzleReach;
        var scatter = new Vector3d(random.NextGaussian(), random.NextGaussian(), random.NextGaussian());
        Vector3d motion = (scatter * Scatter + facing + context.Motion).Normalize();
        context.Level.AddEntity(new SmallFireball(context.Level, from.X, from.Y, from.Z, motion.X, motion.Y,
            motion.Z));
        stack.Shrink(1);
        return stack;
    }
}
