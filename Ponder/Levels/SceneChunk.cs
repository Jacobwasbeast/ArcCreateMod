using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Chunks;
using ConsolesForever.Util;
using ConsolesForever.Util.Math;
using Type = System.Type;

namespace ArcCreate.Ponder.Levels;

internal sealed class SceneChunk : EmptyLevelChunk
{
    private const int ChunkShift = 4;

    private readonly List<Entity> _entities;

    internal SceneChunk(Level level, List<Entity> entities, int x, int z) : base(level, x, z)
    {
        _entities = entities;
    }

    public override void GetEntities(Entity except, AABB box, List<Entity> entities, Predicate<Entity> predicate)
    {
        foreach (Entity entity in _entities)
            if (entity != except && IsFound(entity, box, predicate))
                entities.Add(entity);
    }

    public override void GetEntitiesOfClass(Type type, AABB box, List<Entity> entities, Predicate<Entity> predicate,
        bool exact)
    {
        foreach (Entity entity in _entities)
            if ((type == typeof(Entity) || type == ((object)entity).GetType()) && IsFound(entity, box, predicate))
                entities.Add(entity);
    }

    private bool IsFound(Entity entity, AABB box, Predicate<Entity> predicate)
    {
        return Mth.Floor(entity.X) >> ChunkShift == X && Mth.Floor(entity.Z) >> ChunkShift == Z &&
               entity.BoundingBox.Intersects(box) && (predicate == null || predicate.Apply(entity));
    }
}
