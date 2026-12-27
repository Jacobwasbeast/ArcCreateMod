using System;
using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Stabilizing;

internal sealed class StabilizedParts
{
    private readonly Contraption _contraption;
    private readonly List<(BlockPos Bearing, Direction Facing)> _found = new();
    private readonly List<StabilizedContraptionEntity> _joining = new();

    internal StabilizedParts(Contraption contraption)
    {
        _contraption = contraption;
    }

    internal bool AreStalled
    {
        get
        {
            List<WeakReference<Entity>> riders = _contraption.Entity.GetPassengers();
            for (int i = 0; i < riders.Count; i++)
                if (riders[i].LockRef() is StabilizedContraptionEntity { IsStalled: true })
                    return true;
            return false;
        }
    }

    internal void Add(BlockPos bearing, Direction facing) => _found.Add((bearing, facing));

    internal void Take(Level level)
    {
        foreach ((BlockPos bearing, Direction facing) in _found)
            if (Assemble(level, bearing.Relative(facing), facing) is { } part)
                Start(level, part);
        _found.Clear();
    }

    internal void Join()
    {
        foreach (StabilizedContraptionEntity part in _joining)
            if (!part.Removed)
                part.StartRiding(_contraption.Entity, true);
        _joining.Clear();
    }

    internal void PlaceInWorld(StructureTransform transform)
    {
        foreach (WeakReference<Entity> reference in
                 new List<WeakReference<Entity>>(_contraption.Entity.GetPassengers()))
            if (reference.LockRef() is StabilizedContraptionEntity part)
                part.PlaceAt(transform.Apply(part.Place));
    }

    private StabilizedContraption Assemble(Level level, BlockPos anchor, Direction facing)
    {
        try
        {
            return StabilizedContraption.Assemble(level, anchor, facing, anchor - _contraption.Origin);
        }
        catch (AssemblyException)
        {
            return null;
        }
    }

    private void Start(Level level, StabilizedContraption part)
    {
        StructureMover.Take(level, part);
        var entity = new StabilizedContraptionEntity(level, part);
        level.AddEntity(entity);
        _joining.Add(entity);
    }
}
