using System;
using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Equipment.Worldshaping;

internal sealed class ShaperTool
{
    private readonly Action<Level, List<BlockPos>, Direction, ShaperMaterial> _work;

    private ShaperTool(string id, bool needsMaterial, Action<Level, List<BlockPos>, Direction, ShaperMaterial> work)
    {
        Id = id;
        NameKey = "create.gui.terrainzapper.tool." + id;
        NeedsMaterial = needsMaterial;
        _work = work;
    }

    internal static ShaperTool Fill { get; } = new("fill", true, (level, positions, face, material) =>
    {
        foreach (BlockPos pos in positions)
            if (IsReplaceable(level, pos))
                material.Place(level, pos);
    });

    internal static ShaperTool Place { get; } = new("place", true, (level, positions, face, material) =>
    {
        foreach (BlockPos pos in positions)
            material.Place(level, pos);
    });

    internal static ShaperTool Replace { get; } = new("replace", true, (level, positions, face, material) =>
    {
        foreach (BlockPos pos in positions)
            if (!IsReplaceable(level, pos))
                material.Place(level, pos);
    });

    internal static ShaperTool Clear { get; } = new("clear", false, (level, positions, face, material) =>
    {
        foreach (BlockPos pos in positions)
            level.SetBlockAndUpdate(pos, Blocks.Air.DefaultBlockState);
    });

    internal static ShaperTool Overlay { get; } = new("overlay", true, (level, positions, face, material) =>
    {
        foreach (BlockPos pos in positions)
            if (!IsReplaceable(level, pos) && level.GetBlockState(pos) != material.State &&
                IsReplaceable(level, pos.Above()))
                material.Place(level, pos.Above());
    });

    internal static ShaperTool Flatten { get; } = new("flatten", false,
        (level, positions, face, material) => Flattening.Apply(level, positions, face));

    internal static ShaperTool[] All { get; } = { Fill, Place, Replace, Clear, Overlay, Flatten };

    internal string Id { get; }
    internal string NameKey { get; }
    internal bool NeedsMaterial { get; }

    internal static ShaperTool Find(string id)
    {
        foreach (ShaperTool tool in All)
            if (tool.Id == id)
                return tool;
        return null;
    }

    internal static bool IsReplaceable(Level level, BlockPos pos) => IsReplaceable(level.GetBlockState(pos));

    internal static bool IsReplaceable(BlockState state) => state.GetMaterial().IsReplaceable();

    internal void Run(Level level, List<BlockPos> positions, Direction face, ShaperMaterial material)
    {
        _work(level, positions, face, material);
    }
}
