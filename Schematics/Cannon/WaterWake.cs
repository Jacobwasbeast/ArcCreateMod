using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Schematics.Cannon;

internal sealed class WaterWake
{
    private const int CellsPerTick = 2048;

    private readonly Level _level;
    private readonly BoundingBox _bounds;
    private readonly int _width;
    private readonly int _columns;
    private int _column;

    internal WaterWake(Level level, BoundingBox bounds)
    {
        _level = level;
        _bounds = bounds;
        _width = bounds.GetXSpan() + 2;
        _columns = _width * (bounds.GetZSpan() + 2);
    }

    internal bool Advance()
    {
        for (int cells = 0; cells < CellsPerTick && _column < _columns; _column++)
        {
            int x = _bounds.X0 - 1 + _column % _width;
            int z = _bounds.Z0 - 1 + _column / _width;
            bool isInside = x >= _bounds.X0 && x <= _bounds.X1 && z >= _bounds.Z0 && z <= _bounds.Z1;
            int step = isInside ? _bounds.GetYSpan() + 1 : 1;
            for (int y = _bounds.Y0 - 1; y <= _bounds.Y1 + 1; y += step, cells++)
                Wake(new BlockPos(x, y, z));
        }

        return _column == _columns;
    }

    private void Wake(BlockPos pos)
    {
        if (!_level.HasChunkAt(pos))
            return;
        BlockState state = _level.GetBlockState(pos);
        if (state.GetMaterial() == Material.Water)
            _level.AddToTickNextTick(pos, state.GetBlock(), state.GetBlock().GetTickDelay(_level));
    }
}
