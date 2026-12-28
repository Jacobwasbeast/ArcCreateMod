using System.Collections.Generic;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Schematics.Templates;

internal sealed class SchematicTemplate
{
    private readonly ushort[] _cells;

    internal SchematicTemplate(BlockPos size, BlockState[] palette) : this(size, palette,
        new ushort[size.X * size.Y * size.Z])
    {
    }

    internal SchematicTemplate(BlockPos size, BlockState[] palette, ushort[] cells)
    {
        Size = size;
        Palette = palette;
        _cells = cells;
    }

    internal BlockPos Size { get; }
    internal BlockState[] Palette { get; }
    internal Dictionary<BlockPos, CompoundTag> Data { get; } = new();
    internal List<SchematicEntity> Entities { get; } = new();
    internal int CellCount => _cells.Length;

    internal bool Contains(BlockPos pos)
    {
        return pos.X >= 0 && pos.Y >= 0 && pos.Z >= 0 && pos.X < Size.X && pos.Y < Size.Y && pos.Z < Size.Z;
    }

    internal int GetIndex(BlockPos pos) => Contains(pos) ? _cells[Find(pos)] : 0;

    internal int GetIndex(int cell) => _cells[cell];

    internal void Set(BlockPos pos, int index) => _cells[Find(pos)] = (ushort)index;

    internal BlockPos GetPos(int cell) => GetPos(cell, Size);

    internal static BlockPos GetPos(int cell, BlockPos size)
    {
        return new BlockPos(cell % size.X, cell / size.X / size.Z, cell / size.X % size.Z);
    }

    private int Find(BlockPos pos) => (pos.Y * Size.Z + pos.Z) * Size.X + pos.X;
}
