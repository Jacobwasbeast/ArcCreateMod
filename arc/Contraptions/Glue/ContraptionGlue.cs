using System;
using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Glue;

internal sealed class ContraptionGlue
{
    private const string GlueTag = "Superglue";
    private const int IntsPerArea = 6;

    private readonly HashSet<SuperGlueEntity> _held = new();
    private readonly List<(BlockPos From, BlockPos To)> _areas = new();

    internal void Add(IReadOnlyCollection<SuperGlueEntity> found) => _held.UnionWith(found);

    internal void Take(Contraption contraption)
    {
        foreach (SuperGlueEntity glue in _held)
        {
            if (FindCovered(glue, contraption) is { } area && area.From != area.To)
                _areas.Add(area);
            glue.Remove();
        }

        _held.Clear();
    }

    internal void Place(Level level, StructureTransform transform)
    {
        foreach ((BlockPos from, BlockPos to) in _areas)
        {
            BlockPos first = transform.Apply(from);
            BlockPos second = transform.Apply(to);
            level.AddEntity(new SuperGlueEntity(level, Lowest(first, second), Highest(first, second)));
        }
    }

    internal void Save(CompoundTag tag)
    {
        var packed = new int[_areas.Count * IntsPerArea];
        int i = 0;
        foreach ((BlockPos from, BlockPos to) in _areas)
        {
            packed[i++] = from.X;
            packed[i++] = from.Y;
            packed[i++] = from.Z;
            packed[i++] = to.X;
            packed[i++] = to.Y;
            packed[i++] = to.Z;
        }

        tag.PutIntArray(GlueTag, packed);
    }

    internal void Load(CompoundTag tag)
    {
        _areas.Clear();
        if (!tag.Contains(GlueTag))
            return;
        int[] packed = tag.GetIntArray(GlueTag);
        for (int i = 0; i + IntsPerArea <= packed.Length; i += IntsPerArea)
            _areas.Add((new BlockPos(packed[i], packed[i + 1], packed[i + 2]),
                new BlockPos(packed[i + 3], packed[i + 4], packed[i + 5])));
    }

    private static (BlockPos From, BlockPos To)? FindCovered(SuperGlueEntity glue, Contraption contraption)
    {
        BlockPos? from = null;
        BlockPos? to = null;
        foreach (BlockPos pos in contraption.Blocks.Keys)
        {
            if (!glue.Holds(pos + contraption.Origin))
                continue;
            from = from is { } low ? Lowest(low, pos) : pos;
            to = to is { } high ? Highest(high, pos) : pos;
        }

        return from is { } first && to is { } last ? (first, last) : null;
    }

    private static BlockPos Lowest(BlockPos first, BlockPos second)
    {
        return new BlockPos(Math.Min(first.X, second.X), Math.Min(first.Y, second.Y), Math.Min(first.Z, second.Z));
    }

    private static BlockPos Highest(BlockPos first, BlockPos second)
    {
        return new BlockPos(Math.Max(first.X, second.X), Math.Max(first.Y, second.Y), Math.Max(first.Z, second.Z));
    }
}
