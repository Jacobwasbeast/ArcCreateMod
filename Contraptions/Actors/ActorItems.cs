using ArcCreate.Breaking;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Logistics;
using ArcCreate.Settings.Server;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Contraptions.Actors;

internal static class ActorItems
{
    private const double Lift = 0.5;
    private const float Spread = 0.3f;

    internal static void Collect(ActorContext context, ItemInstance stack)
    {
        if (WorldRules.IsOn(context.Level, WorldRules.StoresMinedItems) && Store(context, stack) ||
            context.Position is not Vector3d position)
            return;
        double speed = context.Level.Random.NextFloat() * Spread;
        Vector3d motion = context.Motion;
        DroppedItems.Drop(context.Level, new Vec3(position.X, position.Y, position.Z), stack,
            new Vec3(motion.X * speed, (motion.Y + Lift) * speed, motion.Z * speed));
    }

    internal static bool Store(ActorContext context, ItemInstance stack)
    {
        if (stack.IsEmpty())
            return true;
        ItemStorages.Insert(context.Contraption.Storage.AllItems, stack, false, out int moved);
        stack.Shrink(moved);
        return stack.IsEmpty();
    }
}
