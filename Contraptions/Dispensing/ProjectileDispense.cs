using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Dispensing;

internal sealed class ProjectileDispense : MovedDispense
{
    private readonly AbstractProjectileDispenseBehavior _behaviour;

    internal ProjectileDispense(AbstractProjectileDispenseBehavior behaviour)
    {
        _behaviour = behaviour;
    }

    protected override int SoundEvent => LevelEvent.SoundDispenserProjectileLaunch;

    protected override ItemInstance Execute(ItemInstance stack, ActorContext context, BlockPos pos, Vector3d facing)
    {
        Vector3d from = Vector3d.CentreOf(pos) + facing * MuzzleReach;
        IProjectile projectile = _behaviour.GetProjectile(context.Level, new PositionImpl(from.X, from.Y, from.Z),
            stack.Copy());
        Vector3d motion = facing * _behaviour.GetPower() + context.Motion;
        projectile.Shoot(motion.X, motion.Y, motion.Z, (float)motion.Length, _behaviour.GetUncertainty());
        context.Level.AddEntity((Entity)projectile);
        stack.Shrink(1);
        return stack;
    }
}
