using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Glue;

internal sealed class GlueLookup
{
    private const int ChunkBits = 4;
    private const double ChunkSize = 16.0;
    private const double SearchReach = 16.0;

    private readonly Level _level;
    private readonly Dictionary<(int X, int Z), List<SuperGlueEntity>> _nearby = new();
    private readonly HashSet<SuperGlueEntity> _found = new();

    internal GlueLookup(Level level)
    {
        _level = level;
    }

    internal IReadOnlyCollection<SuperGlueEntity> Found => _found;

    internal bool Joins(BlockPos pos, Direction side)
    {
        BlockPos next = pos.Relative(side);
        foreach (SuperGlueEntity glue in FindNearby(pos.X >> ChunkBits, pos.Z >> ChunkBits))
        {
            if (!glue.Holds(pos) || !glue.Holds(next))
                continue;
            _found.Add(glue);
            return true;
        }

        return false;
    }

    private List<SuperGlueEntity> FindNearby(int chunkX, int chunkZ)
    {
        if (_nearby.TryGetValue((chunkX, chunkZ), out List<SuperGlueEntity> nearby))
            return nearby;
        nearby = new List<SuperGlueEntity>();
        double x = chunkX * ChunkSize;
        double z = chunkZ * ChunkSize;
        AABB area = AABB.NewTemp(x - SearchReach, 0.0, z - SearchReach, x + ChunkSize + SearchReach,
            Level.MaxBuildHeight, z + ChunkSize + SearchReach);
        foreach (Entity entity in _level.GetEntitiesOfClass(typeof(SuperGlueEntity), area))
            if (!entity.Removed)
                nearby.Add((SuperGlueEntity)entity);
        _nearby.Add((chunkX, chunkZ), nearby);
        return nearby;
    }
}
