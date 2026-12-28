using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Fans.Treatments;

internal abstract class AirTreatment
{
    private const int ItemParticleInterval = 8;

    protected AirTreatment(string name, AirLook look)
    {
        Name = name;
        Look = look;
    }

    internal string Name { get; }
    internal AirLook Look { get; }

    internal abstract bool IsSource(Level level, BlockPos pos);

    internal abstract bool Accepts(ItemInstance stack);

    internal abstract void Treat(Level level, ItemInstance stack, List<ItemInstance> results);

    internal abstract void Affect(Level level, Entity entity);

    internal void ShowOnItem(Level level, double x, double y, double z)
    {
        if (level.Random.NextInt(ItemParticleInterval) == 0)
            ShowParticles(level, x, y, z);
    }

    protected abstract void ShowParticles(Level level, double x, double y, double z);
}
