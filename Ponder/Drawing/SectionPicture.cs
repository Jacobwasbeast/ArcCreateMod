using System;
using System.Collections.Generic;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Levels;
using ArcCreate.Rendering;
using ArcCreate.Rendering.Contraptions;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Drawing;

internal sealed class SectionPicture : IDisposable
{
    private const int CellBits = 2;
    private const int CellSize = 1 << CellBits;

    private readonly Dictionary<BlockPos, SectionCell> _cells = new();
    private readonly HashSet<BlockPos> _stale = new();
    private readonly List<BlockEntity> _entities = new();
    private Selection _shown = Selection.Nothing;
    private int _loads = ModelLoads.Count;

    internal IReadOnlyList<BlockEntity> Entities => _entities;

    public void Dispose()
    {
        foreach (SectionCell cell in _cells.Values)
            cell.Dispose();
        _cells.Clear();
    }

    internal void Show(Selection selection)
    {
        if (selection == _shown)
            return;
        foreach (BlockPos pos in selection.Blocks)
            if (!_shown.Contains(pos))
                MarkStale(pos);
        foreach (BlockPos pos in _shown.Blocks)
            if (!selection.Contains(pos))
                MarkStale(pos);
        _shown = selection;
    }

    internal void MarkChanged(HashSet<BlockPos> changed)
    {
        foreach (BlockPos pos in changed)
            if (_shown.Contains(pos))
                MarkStale(pos);
    }

    internal void Update(SceneLevel level)
    {
        if (_loads != ModelLoads.Count)
        {
            _loads = ModelLoads.Count;
            _stale.UnionWith(_cells.Keys);
        }

        if (_stale.Count == 0)
            return;
        level.Shown = _shown.Blocks;
        level.IsRecording = true;
        var renderer = new BlockRenderer(level);
        foreach (BlockPos key in _stale)
            Record(level, renderer, key);
        level.IsRecording = false;
        level.Shown = null;
        _stale.Clear();
        _entities.Clear();
        foreach ((BlockPos pos, BlockEntity entity) in level.Machines)
            if (_shown.Contains(pos) && BlockEntityRenderDispatcher.Instance.HasRenderer(entity))
                _entities.Add(entity);
    }

    internal void Draw(bool isTranslucent)
    {
        foreach (SectionCell cell in _cells.Values)
            cell.Draw(isTranslucent);
    }

    private void MarkStale(BlockPos pos)
    {
        for (int x = pos.X - 1 >> CellBits; x <= pos.X + 1 >> CellBits; x++)
            for (int y = pos.Y - 1 >> CellBits; y <= pos.Y + 1 >> CellBits; y++)
                for (int z = pos.Z - 1 >> CellBits; z <= pos.Z + 1 >> CellBits; z++)
                    _stale.Add(new BlockPos(x, y, z));
    }

    private void Record(SceneLevel level, BlockRenderer renderer, BlockPos key)
    {
        if (_cells.Remove(key, out SectionCell before))
            before.Dispose();
        int solid = Record(level, renderer, key, false);
        int translucent = Record(level, renderer, key, true);
        if (solid != SectionCell.Nothing || translucent != SectionCell.Nothing)
            _cells.Add(key, new SectionCell(solid, translucent));
    }

    private int Record(SceneLevel level, BlockRenderer renderer, BlockPos key, bool isTranslucent)
    {
        int list = SectionCell.Nothing;
        bool drew = false;
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        for (int i = 0; i < CellSize * CellSize * CellSize; i++)
        {
            var pos = new BlockPos((key.X << CellBits) + i % CellSize, (key.Y << CellBits) + i / CellSize % CellSize,
                (key.Z << CellBits) + i / CellSize / CellSize);
            BlockState state = level.GetBlockState(pos);
            if (state.GetBlock() == Blocks.Air || state.GetBlock().GetRenderLayer() != 0 != isTranslucent)
                continue;
            if (list == SectionCell.Nothing)
            {
                list = GlStateManager.GenLists(1);
                GlStateManager.NewList(list, 0);
                builder.Begin();
            }

            int first = builder.RawBufferIndex;
            if (!renderer.TesselateInWorld(state, pos, null, null))
                continue;
            drew = true;
            VertexShading.UseLighting(builder, first <= builder.RawBufferIndex ? first : 0);
        }

        if (list == SectionCell.Nothing)
            return list;
        builder.End();
        GlStateManager.EndList(list);
        if (drew)
            return list;
        GlStateManager.DeleteLists(list, 1);
        return SectionCell.Nothing;
    }
}
