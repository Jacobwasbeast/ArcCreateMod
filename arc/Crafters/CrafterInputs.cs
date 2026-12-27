using System.Collections.Generic;
using ArcCreate.Kinetics;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Crafters;

internal sealed class CrafterInputs
{
    private const string MembersTag = "Data";
    private const string LeaderTag = "Controller";
    private const string LeaderXTag = "X";
    private const string LeaderYTag = "Y";
    private const string LeaderZTag = "Z";

    private readonly CrafterBlockEntity _crafter;
    private readonly List<BlockPos> _members = new();
    private BlockPos? _toLeader;

    internal CrafterInputs(CrafterBlockEntity crafter)
    {
        _crafter = crafter;
    }

    internal BlockPos LeaderPos => _toLeader is { } offset ? _crafter.Pos + offset : _crafter.Pos;

    internal int Count => Leader == null ? 0 : Leader._members.Count + 1;

    private CrafterInputs Leader => _toLeader == null ? this : Find(_crafter.Level, LeaderPos)?.Inputs;

    internal static CrafterBlockEntity Find(LevelSource level, BlockPos pos)
    {
        return level.GetBlockEntity(pos) as CrafterBlockEntity;
    }

    internal static bool AreJoined(CrafterBlockEntity first, CrafterBlockEntity second)
    {
        return first.Inputs.LeaderPos.Equals(second.Inputs.LeaderPos);
    }

    internal static void Toggle(CrafterBlockEntity first, CrafterBlockEntity second)
    {
        if (AreJoined(first, second))
            Split(first, second);
        else if (first.Inputs.Leader is { } leader && second.Inputs.Leader is { } joining)
            leader.Lead(joining.GetPositions());
    }

    internal List<CrafterBlockEntity> CollectInOrder()
    {
        var crafters = new List<CrafterBlockEntity>();
        if (Leader is not { } leader)
            return crafters;
        foreach (BlockPos pos in leader.GetPositions())
            if (Find(_crafter.Level, pos) is { } crafter)
                crafters.Add(crafter);
        Direction right = HorizontalKineticBlock.FacingOf(leader._crafter.Layout).GetCounterClockWise();
        crafters.Sort((a, b) => a.Pos.Y != b.Pos.Y
            ? b.Pos.Y.CompareTo(a.Pos.Y)
            : AlongRow(a.Pos, right).CompareTo(AlongRow(b.Pos, right)));
        return crafters;
    }

    internal void Load(CompoundTag tag)
    {
        _members.Clear();
        _toLeader = tag.GetBoolean(LeaderTag) || !tag.Contains(LeaderXTag)
            ? null
            : new BlockPos(tag.GetInt(LeaderXTag), tag.GetInt(LeaderYTag), tag.GetInt(LeaderZTag));
        int[] offsets = tag.GetIntArray(MembersTag);
        for (int i = 0; i + 2 < offsets.Length; i += 3)
            _members.Add(new BlockPos(offsets[i], offsets[i + 1], offsets[i + 2]));
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutBoolean(LeaderTag, _toLeader == null);
        if (_toLeader is { } offset)
        {
            tag.PutInt(LeaderXTag, offset.X);
            tag.PutInt(LeaderYTag, offset.Y);
            tag.PutInt(LeaderZTag, offset.Z);
        }

        var offsets = new int[_members.Count * 3];
        for (int i = 0; i < _members.Count; i++)
        {
            offsets[i * 3] = _members[i].X;
            offsets[i * 3 + 1] = _members[i].Y;
            offsets[i * 3 + 2] = _members[i].Z;
        }

        tag.PutIntArray(MembersTag, offsets);
        return tag;
    }

    private static int AlongRow(BlockPos pos, Direction right) => pos.X * right.StepX + pos.Z * right.StepZ;

    private static void Split(CrafterBlockEntity first, CrafterBlockEntity second)
    {
        if (first.Inputs.Leader is not { } leader)
            return;
        List<BlockPos> staying = leader.GetPositions();
        staying.Remove(first.Pos);
        staying.Remove(second.Pos);
        var leaving = new List<BlockPos> { second.Pos };
        for (int i = 0; i < leaving.Count; i++)
            foreach (Direction side in Direction.Values)
                if (staying.Remove(leaving[i].Relative(side)))
                    leaving.Add(leaving[i].Relative(side));
        leaving.RemoveAt(0);
        first.Inputs.Reset();
        second.Inputs.Reset();
        first.Inputs.Lead(staying);
        second.Inputs.Lead(leaving);
    }

    private void Reset()
    {
        _toLeader = null;
        _members.Clear();
    }

    private void Lead(List<BlockPos> positions)
    {
        foreach (BlockPos pos in positions)
        {
            if (Find(_crafter.Level, pos) is not { } crafter)
                continue;
            crafter.Inputs._members.Clear();
            crafter.Inputs._toLeader = _crafter.Pos - pos;
            _members.Add(pos - _crafter.Pos);
        }

        foreach (BlockPos pos in GetPositions())
            Find(_crafter.Level, pos)?.OnInputsChanged();
    }

    private List<BlockPos> GetPositions()
    {
        var positions = new List<BlockPos>(_members.Count + 1) { _crafter.Pos };
        foreach (BlockPos offset in _members)
            positions.Add(_crafter.Pos + offset);
        return positions;
    }
}
