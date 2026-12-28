using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Dispensing;

internal sealed class FireworkDispense : MovedDispense
{
    private const float Velocity = 0.5f;
    private const float Inaccuracy = 1.0f;

    protected override int SoundEvent => LevelEvent.SoundFireworkShoot;

    protected override ItemInstance Execute(ItemInstance stack, ActorContext context, BlockPos pos, Vector3d facing)
    {
        Vector3d from = Vector3d.CentreOf(pos) + facing * MuzzleReach;
        var rocket = new FireworksRocketEntity(context.Level, stack, null, from.X, from.Y, from.Z, true);
        rocket.Shoot(facing.X, facing.Y, facing.Z, Velocity, Inaccuracy);
        context.Level.AddEntity(rocket);
        stack.Shrink(1);
        return stack;
    }
}
