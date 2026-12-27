using System.Collections.Generic;
using ArcCreate.Redstone.Contacts;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Elevators;

internal sealed class ElevatorColumn
{
    private readonly Level _level;
    private readonly List<int> _heights = new();

    internal ElevatorColumn(Level level, ColumnCoords coords)
    {
        _level = level;
        Coords = coords;
    }

    internal ColumnCoords Coords { get; }
    internal bool IsActive { get; private set; }
    internal int? Target { get; private set; }
    internal int Version { get; private set; }
    internal IReadOnlyList<int> Heights => _heights;
    internal bool IsUnused => _heights.Count == 0 && !IsActive;

    internal ElevatorContactBlockEntity FindContact(int y)
    {
        BlockPos pos = Coords.At(y);
        return _level.HasChunkAt(pos) ? _level.GetBlockEntity(pos) as ElevatorContactBlockEntity : null;
    }

    internal void Add(int y)
    {
        int index = _heights.BinarySearch(y);
        if (index >= 0)
            return;
        _heights.Insert(~index, y);
        MarkRenamed();
    }

    internal void Remove(int y)
    {
        if (_heights.Remove(y))
            MarkRenamed();
        ElevatorColumns.DropUnused(_level, this);
    }

    internal void MarkRenamed() => Version++;

    internal void SetActive(bool isActive)
    {
        IsActive = isActive;
        MarkUnsaved();
        ElevatorColumns.DropUnused(_level, this);
    }

    internal void SetTarget(int y)
    {
        Target = y;
        MarkUnsaved();
    }

    internal List<Floor> ListFloors()
    {
        var floors = new List<Floor>(_heights.Count);
        foreach (int y in _heights)
            if (FindContact(y) is { } contact)
                floors.Add(new Floor(y, contact.ShortName, contact.LongName));
        return floors;
    }

    internal void Announce(string floor)
    {
        foreach (int y in _heights)
            FindContact(y)?.ShowFloor(floor);
    }

    internal void ConvertContacts()
    {
        for (int y = 0; y < Level.MaxBuildHeight; y++)
        {
            BlockPos pos = Coords.At(y);
            BlockState state = _level.GetBlockState(pos);
            if (state.GetBlock() is ContactBlock && TurnableBlock.FacingOf(state) == Coords.Side)
                _level.SetBlockAndUpdate(pos, ElevatorContactBlock.Replace(state));
        }
    }

    private void MarkUnsaved()
    {
        foreach (int y in _heights)
            if (FindContact(y) is { } contact)
                _level.BlockEntityChanged(contact.Pos, contact);
    }
}
