using System.Collections.Generic;
using ConsolesForever.Levels;

namespace ArcCreate.Kinetics;

public sealed class KineticNetwork
{
    private readonly HashSet<KineticBlockEntity> _members = new();
    private bool _started;
    private float _capacity;
    private float _stress;
    private float _unloadedCapacity;
    private float _unloadedStress;
    private int _unloadedMembers;

    internal KineticNetwork(Level level, long id)
    {
        Level = level;
        Id = id;
    }

    internal Level Level { get; }
    internal long Id { get; }

    internal void Restore(KineticBlockEntity member, float capacity, float stress, int size)
    {
        if (!_started)
        {
            _started = true;
            _capacity = capacity;
            _stress = stress;
            _unloadedCapacity = capacity;
            _unloadedStress = stress;
            _unloadedMembers = size;
        }

        if (!_members.Add(member))
            return;
        _unloadedCapacity = System.Math.Max(0.0f, _unloadedCapacity - member.ProvidedCapacity);
        _unloadedStress = System.Math.Max(0.0f, _unloadedStress - member.AppliedStress);
        _unloadedMembers = System.Math.Max(0, _unloadedMembers - 1);
    }

    internal void Unload(KineticBlockEntity member)
    {
        if (!_members.Remove(member))
            return;
        _unloadedCapacity += member.ProvidedCapacity;
        _unloadedStress += member.AppliedStress;
        _unloadedMembers++;
        DropIfEmpty();
    }

    internal void Add(KineticBlockEntity member)
    {
        _started = true;
        if (!_members.Add(member))
            return;
        member.Follow(_capacity, _stress, Size);
        member.MarkNetworkChanged();
    }

    internal void Remove(KineticBlockEntity member)
    {
        if (!_members.Remove(member))
            return;
        member.Follow(0.0f, 0.0f, 0);
        foreach (KineticBlockEntity other in _members)
        {
            other.MarkNetworkChanged();
            break;
        }

        DropIfEmpty();
    }

    internal void Update()
    {
        float capacity = _unloadedCapacity;
        float stress = _unloadedStress;
        foreach (KineticBlockEntity member in _members)
        {
            capacity += member.ProvidedCapacity;
            stress += member.AppliedStress;
        }

        if (capacity == _capacity && stress == _stress)
            return;
        _capacity = capacity;
        _stress = stress;
        Refresh();
    }

    internal void Refresh()
    {
        foreach (KineticBlockEntity member in new List<KineticBlockEntity>(_members))
            member.Follow(_capacity, _stress, Size);
    }

    private int Size => _members.Count + _unloadedMembers;

    private void DropIfEmpty()
    {
        if (_members.Count == 0)
            KineticNetworks.Drop(this);
    }
}
