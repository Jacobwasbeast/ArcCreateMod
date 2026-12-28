using System.Collections.Generic;
using ArcCreate.Contraptions.Collisions;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions;

internal sealed class ContraptionWorld
{
    private static readonly List<ContraptionEntity> s_none = new();

    private readonly Dictionary<Level, List<ContraptionEntity>> _loaded = new();
    private readonly ContraptionCollider _collider = new();

    internal void Add(Entity entity)
    {
        if (entity is not ContraptionEntity contraption)
            return;
        if (!_loaded.TryGetValue(entity.Level, out List<ContraptionEntity> loaded))
        {
            loaded = new List<ContraptionEntity>();
            _loaded.Add(entity.Level, loaded);
        }

        if (!loaded.Contains(contraption))
            loaded.Add(contraption);
    }

    internal void Remove(Entity entity)
    {
        if (entity is ContraptionEntity contraption &&
            _loaded.TryGetValue(entity.Level, out List<ContraptionEntity> loaded) &&
            loaded.Remove(contraption) && loaded.Count == 0)
            _loaded.Remove(entity.Level);
    }

    internal IReadOnlyList<ContraptionEntity> GetLoaded(Level level)
    {
        return _loaded.TryGetValue(level, out List<ContraptionEntity> loaded) ? loaded : s_none;
    }

    internal void Tick(Level level)
    {
        if (!_loaded.TryGetValue(level, out List<ContraptionEntity> loaded))
            return;
        for (int i = loaded.Count - 1; i >= 0; i--)
        {
            if (loaded[i].Removed)
                loaded.RemoveAt(i);
            else
                _collider.Collide(loaded[i], loaded);
        }
    }

    internal void Forget(Level level) => _loaded.Remove(level);

    internal void Clear() => _loaded.Clear();
}
