using System.Collections.Generic;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Elevators;

internal static class ElevatorColumns
{
    private static readonly Dictionary<Level, Dictionary<ColumnCoords, ElevatorColumn>> s_levels = new();

    internal static ElevatorColumn Find(Level level, ColumnCoords coords)
    {
        return s_levels.TryGetValue(level, out Dictionary<ColumnCoords, ElevatorColumn> columns) &&
               columns.TryGetValue(coords, out ElevatorColumn column)
            ? column
            : null;
    }

    internal static ElevatorColumn GetOrCreate(Level level, ColumnCoords coords)
    {
        if (!s_levels.TryGetValue(level, out Dictionary<ColumnCoords, ElevatorColumn> columns))
        {
            columns = new Dictionary<ColumnCoords, ElevatorColumn>();
            s_levels.Add(level, columns);
        }

        if (!columns.TryGetValue(coords, out ElevatorColumn column))
        {
            column = new ElevatorColumn(level, coords);
            columns.Add(coords, column);
        }

        return column;
    }

    internal static void DropUnused(Level level, ElevatorColumn column)
    {
        if (column.IsUnused && s_levels.TryGetValue(level, out Dictionary<ColumnCoords, ElevatorColumn> columns))
            columns.Remove(column.Coords);
    }

    internal static void Forget(Level level) => s_levels.Remove(level);

    internal static void Clear() => s_levels.Clear();
}
