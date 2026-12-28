using System.Collections.Generic;
using ConsolesForever.Entities;
using ConsolesForever.Levels.Chunks;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Riding;

/// <summary>
/// Brings back the riders of contraptions that ride something themselves. A chunk that loads again before it was
/// written to disk restores only the direct riders of its entities.
/// </summary>
internal static class LostRiders
{
    internal static void Return(LevelChunk chunk)
    {
        List<ContraptionEntity> waiting = null;
        for (int i = 0; i < chunk.EntitySectionCount; i++)
            foreach (Entity entity in chunk.EntitySections[i])
                if (entity is ContraptionEntity contraption)
                    (waiting ??= new List<ContraptionEntity>()).Add(contraption);
        if (waiting == null)
            return;
        var returned = new List<Entity>();
        foreach (ContraptionEntity contraption in waiting)
            Return(contraption, chunk, returned);
        if (returned.Count > 0)
            chunk.Level.AddEntities(returned);
    }

    private static void Return(ContraptionEntity contraption, LevelChunk chunk, List<Entity> returned)
    {
        if (contraption.TakeSavedRiders() is not { } riders)
            return;
        for (int i = 0; i < riders.Size(); i++)
        {
            if (EntityIO.NewEntity(riders.GetCompound(i), chunk.Level) is not { } rider)
                continue;
            chunk.AddEntity(rider);
            returned.Add(rider);
            rider.StartRiding(contraption, true);
            if (rider is ContraptionEntity part)
                Return(part, chunk, returned);
        }
    }
}
