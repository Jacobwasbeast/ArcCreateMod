using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Glue;
using ArcCreate.Schematics.Files;
using ArcCreate.Schematics.Requirements;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Decoration;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Schematics.Templates;

internal sealed class SchematicCapture
{
    private const int CellsPerStep = 8192;

    private static readonly string[] s_ownTags = { "x", "y", "z" };

    private readonly Level _level;
    private readonly BlockPos _from;
    private readonly BlockPos _size;
    private readonly ushort[] _cells;
    private readonly List<BlockState> _palette = new() { Blocks.Air.DefaultBlockState };
    private readonly Dictionary<BlockState, ushort> _indices = new();
    private readonly Dictionary<BlockPos, CompoundTag> _data = new();
    private readonly List<SchematicEntity> _entities = new();
    private int _next;

    internal SchematicCapture(Level level, BoundingBox area)
    {
        _level = level;
        _from = new BlockPos(area.X0, area.Y0, area.Z0);
        _size = new BlockPos(area.GetXSpan(), area.GetYSpan(), area.GetZSpan());
        _cells = new ushort[_size.X * _size.Y * _size.Z];
        _indices.Add(_palette[0], 0);
        _indices.Add(Blocks.StructureVoid.DefaultBlockState, 0);
        AddEntities(area);
    }

    internal static bool IsTooLarge(BoundingBox area)
    {
        return area.GetXSpan() > SchematicLimits.LongestSide || area.GetZSpan() > SchematicLimits.LongestSide ||
               (long)area.GetXSpan() * area.GetYSpan() * area.GetZSpan() > SchematicLimits.MostCells;
    }

    internal bool Advance()
    {
        int end = Math.Min(_next + CellsPerStep, _cells.Length);
        for (; _next < end; _next++)
            Add(_next);
        return _next == _cells.Length;
    }

    internal SchematicTemplate Finish()
    {
        var template = new SchematicTemplate(_size, _palette.ToArray(), _cells);
        foreach ((BlockPos pos, CompoundTag data) in _data)
            template.Data.Add(pos, data);
        template.Entities.AddRange(_entities);
        return template;
    }

    private void Add(int cell)
    {
        BlockPos local = SchematicTemplate.GetPos(cell, _size);
        BlockPos pos = _from + local;
        BlockState state = _level.GetBlockState(pos);
        if (!_indices.TryGetValue(state, out ushort index))
        {
            index = (ushort)_palette.Count;
            _palette.Add(state);
            _indices.Add(state, index);
        }

        _cells[cell] = index;
        if (index == 0 || state.GetBlock() is not IEntityBlock || _level.GetBlockEntity(pos) is not { } entity)
            return;
        CompoundTag data = entity.Save(new CompoundTag());
        foreach (string tag in s_ownTags)
            data.Remove(tag);
        _data.Add(local, data);
    }

    private void AddEntities(BoundingBox area)
    {
        AABB box = AABB.NewTemp(area.X0, area.Y0, area.Z0, area.X1 + 1.0, area.Y1 + 1.0, area.Z1 + 1.0);
        foreach (Entity entity in _level.GetEntities(null, box, null))
        {
            Entity shown = entity is SuperGlueEntity glue ? glue.Crop(area) : entity;
            if (shown is not HangingEntity && EntityCosts.Of(shown).IsInvalid ||
                _entities.Count >= SchematicLimits.MostEntities)
                continue;
            var data = new CompoundTag();
            if (!shown.Save(data))
                continue;
            BlockPos block = shown is HangingEntity hanging
                ? hanging.GetPos()
                : new BlockPos(shown.X, shown.Y, shown.Z);
            _entities.Add(new SchematicEntity(
                new Vec3(shown.X - _from.X, shown.Y - _from.Y, shown.Z - _from.Z), block - _from, data));
        }
    }
}
