using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Dispensing;

internal sealed class SpawnEggDispense : MovedDispense
{
    private const double MotionShare = 2.0;

    protected override ItemInstance Execute(ItemInstance stack, ActorContext context, BlockPos pos, Vector3d facing)
    {
        Level level = context.Level;
        BlockPos cell = pos + (facing + new Vector3d(MuzzleReach, MuzzleReach, MuzzleReach)).ToBlockPos();
        int error = 0;
        Entity entity = SpawnEggItem.GetMob(level, SpawnEggItem.GetNamedIdFrom(stack), cell.X + 0.5, cell.Y,
            cell.Z + 0.5, ref error, "");
        if (entity == null)
            return stack;
        if (entity is Mob mob && stack.HasCustomHoverName())
            mob.SetCustomName(stack.GetHoverName(), stack.GetOwnerUUID(), stack.WasCreatedByRestrictedPlayer());
        level.AddEntity(entity);
        Vector3d motion = context.Motion * MotionShare;
        entity.Xd = motion.X;
        entity.Yd = motion.Y;
        entity.Zd = motion.Z;
        stack.Shrink(1);
        return stack;
    }
}
