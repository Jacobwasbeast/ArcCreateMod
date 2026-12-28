using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Controls;
using ArcCreate.Contraptions.Pulleys;
using ArcCreate.Decoration.Doors;
using ArcCreate.Redstone.Contacts;
using ArcCreate.Settings.Server;
using ArcCreate.Wrenches;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Elevators;

internal sealed class ElevatorContraption : PulleyContraption
{
    internal new const string Id = "elevator";
    private const string ArrivedTag = "Arrived";
    private const string ColumnTag = "Column";
    private const string ContactTag = "ContactY";
    private const string HighestTag = "MaxContactY";
    private const string LowestTag = "MinContactY";
    private const string FloorsTag = "Floors";
    private const int CompoundTagType = 10;

    private ColumnCoords _column;
    private int _highest;
    private int _lowest;
    private int _floorsVersion = -1;

    internal bool HasArrived { get; set; }
    internal int ContactHeight { get; private set; }
    internal int ShownTarget { get; set; }
    internal IReadOnlyList<Floor> Floors { get; private set; } = new List<Floor>();
    internal ColumnCoords Column => _column.From(Anchor);
    internal int CurrentHeight => (int)Math.Round(Entity.Y) + ContactHeight;
    internal override ControlsTask Controls => FloorTask.Instance;
    internal override string TypeId => Id;

    internal static new ElevatorContraption Assemble(Level level, BlockPos pulley, int length)
    {
        var contraption = new ElevatorContraption();
        contraption.Gather(level, pulley, length);
        if (contraption.Blocks.Count == 0)
            return null;
        contraption.FindColumn();
        if (ElevatorColumns.Find(level, contraption.Column) is { IsActive: true })
            throw new AssemblyException("column_conflict");
        contraption._highest = pulley.Y - 1 + contraption.ContactHeight;
        contraption._lowest = contraption._highest - ContraptionSettings.LongestRope.Value;
        return contraption;
    }

    private void FindColumn()
    {
        int contacts = 0;
        foreach (MovedBlock block in Blocks.Values)
        {
            if (block.State.GetBlock() is not ContactBlock)
                continue;
            Direction facing = TurnableBlock.FacingOf(block.State);
            if (facing.Axis == DirectionAxis.Y)
                continue;
            contacts++;
            BlockPos reached = block.Pos.Relative(facing);
            _column = new ColumnCoords(reached.X, reached.Z, facing.GetOpposite());
            ContactHeight = reached.Y;
        }

        if (contacts != 1)
            throw new AssemblyException(contacts == 0 ? "no_contacts" : "too_many_contacts");
    }

    internal bool Reaches(int y) => y >= _lowest && y <= _highest;

    internal int? FindTarget(Level level)
    {
        return ElevatorColumns.Find(level, Column)?.Target is int target && Reaches(target) ? target : null;
    }

    internal bool RefreshFloors(Level level)
    {
        if (ElevatorColumns.Find(level, Column) is not { } column || column.Version == _floorsVersion)
            return false;
        _floorsVersion = column.Version;
        Floors = column.ListFloors();
        return true;
    }

    internal Floor? FindShownFloor()
    {
        foreach (Floor floor in Floors)
            if (floor.Y == ShownTarget)
                return floor;
        return null;
    }

    internal void ShowFloors(IReadOnlyList<Floor> floors) => Floors = floors;

    internal void AnnounceFloor(Level level, BlockPos contact)
    {
        if (level.GetBlockEntity(contact) is ElevatorContactBlockEntity reached)
            ElevatorColumns.Find(level, Column)?.Announce(reached.ShortName);
    }

    internal override DoorControl? FindDoorControl(Level level)
    {
        return HasArrived && FindTarget(level) is int target
            ? ElevatorColumns.Find(level, Column).FindContact(target)?.Doors
            : null;
    }

    internal override void SaveDetails(CompoundTag tag)
    {
        base.SaveDetails(tag);
        tag.PutBoolean(ArrivedTag, HasArrived);
        tag.Put(ColumnTag, _column.Save());
        tag.PutInt(ContactTag, ContactHeight);
        tag.PutInt(HighestTag, _highest);
        tag.PutInt(LowestTag, _lowest);
        var floors = new ListTag();
        foreach (Floor floor in Floors)
            floors.Add(floor.Save());
        tag.Put(FloorsTag, floors);
    }

    internal override void LoadDetails(CompoundTag tag)
    {
        base.LoadDetails(tag);
        HasArrived = tag.GetBoolean(ArrivedTag);
        _column = ColumnCoords.Load(tag.GetCompound(ColumnTag));
        ContactHeight = tag.GetInt(ContactTag);
        _highest = tag.GetInt(HighestTag);
        _lowest = tag.GetInt(LowestTag);
        ListTag saved = tag.GetList(FloorsTag, CompoundTagType);
        var floors = new List<Floor>(saved.Size());
        for (int i = 0; i < saved.Size(); i++)
            floors.Add(Floor.Load(saved.GetCompound(i)));
        Floors = floors;
    }
}
