using System;
using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Equipment.Worldshaping.Brushes;

internal abstract class Brush
{
    private readonly string[] _sizeKeys;

    protected Brush(string id, params string[] sizeNames)
    {
        Id = id;
        NameKey = "create.gui.terrainzapper.brush." + id;
        _sizeKeys = new string[sizeNames.Length];
        for (int i = 0; i < sizeNames.Length; i++)
            _sizeKeys[i] = "create.generic." + sizeNames[i];
    }

    internal static Brush[] All { get; } =
    {
        new CuboidBrush(), new SphereBrush(), new CylinderBrush(), new SearchBrush("surface", true),
        new SearchBrush("cluster", false)
    };

    internal string Id { get; }
    internal string NameKey { get; }
    internal int SizeCount => _sizeKeys.Length;
    internal virtual ShaperTool[] Tools => ShaperTool.All;
    internal virtual bool DependsOnWorld => false;

    internal static Brush Find(string id)
    {
        foreach (Brush brush in All)
            if (brush.Id == id)
                return brush;
        return null;
    }

    internal string GetSizeKey(int index) => _sizeKeys[index];

    internal abstract int GetSmallest(int index);

    internal abstract int GetLargest(int index);

    internal BlockPos Limit(BlockPos size)
    {
        return new BlockPos(Limit(0, size.X), Limit(1, size.Y), Limit(2, size.Z));
    }

    internal virtual ShaperTool Redirect(ShaperTool tool) => tool;

    internal virtual BlockPos GetOffset(BlockPos size, Direction face, ShaperPlacement placement) => BlockPos.Zero;

    internal abstract void AddPositions(Level level, BlockPos target, Direction face, BlockPos size, ShaperTool tool,
        List<BlockPos> positions);

    private int Limit(int index, int value)
    {
        return index < SizeCount ? Math.Clamp(value, GetSmallest(index), GetLargest(index)) : value;
    }
}
