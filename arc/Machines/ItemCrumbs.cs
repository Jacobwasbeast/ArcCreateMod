using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Machines;

internal static class ItemCrumbs
{
    internal static void Throw(Level level, ItemInstance stack, Vec3 from, Vec3 motion)
    {
        level.AddParticle(ParticleType.ParticleIconCrack, from.X, from.Y, from.Z, motion.X, motion.Y, motion.Z,
            new[] { Item.GetId(stack.GetItem()), stack.AuxValue });
    }

    internal static float Scatter(Level level, float reach) => (level.Random.NextFloat() - 0.5f) * 2.0f * reach;
}
