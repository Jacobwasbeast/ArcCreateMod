using System;
using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Items;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Logistics.Tunnels;

internal sealed class TunnelDistributor
{
    private readonly List<TunnelOutput> _filtered = new();
    private readonly List<TunnelOutput> _others = new();
    private int[] _rooms = Array.Empty<int>();
    private int[] _shares = Array.Empty<int>();

    internal int Turn { get; set; }

    internal bool FindOutputs(List<BrassTunnelBlockEntity> group, ItemInstance stack, Direction enteredFrom)
    {
        _filtered.Clear();
        _others.Clear();
        for (int i = 0; i < group.Count; i++)
        {
            if (group[i].Belt is not { } belt || belt.Controller == null)
                continue;
            Direction front = belt.MovementFacing;
            if (i > 0)
                enteredFrom = null;
            foreach (Direction side in DirectionPlane.Horizontal.Iterator())
                if (side.Axis != front.Axis && side != enteredFrom)
                    Add(new TunnelOutput(group[i], belt, side), stack);
            if (belt.Speed != 0.0f && front != enteredFrom)
                Add(new TunnelOutput(group[i], belt, front), stack);
        }

        return _filtered.Count + _others.Count > 0;
    }

    internal void Distribute(ItemInstance stack, TunnelMode mode, Random random)
    {
        Distribute(_filtered, stack, mode, random);
        Distribute(_others, stack, mode, random);
        _filtered.Clear();
        _others.Clear();
    }

    private void Add(TunnelOutput output, ItemInstance stack)
    {
        if (output.IsOpenTo(stack))
            (output.HasFilter ? _filtered : _others).Add(output);
    }

    private void Distribute(List<TunnelOutput> outputs, ItemInstance stack, TunnelMode mode, Random random)
    {
        if (outputs.Count == 0 || stack.IsEmpty())
            return;
        int first = mode.IsRandom ? random.NextInt(outputs.Count) : mode.TakesTurns ? Turn % outputs.Count : 0;
        if (mode.Splits ? Share(outputs, stack, first, mode.IsForced) : GiveToOne(outputs, stack, first, mode))
            Turn = (Turn + 1) % outputs.Count;
    }

    private static bool GiveToOne(List<TunnelOutput> outputs, ItemInstance stack, int first, TunnelMode mode)
    {
        for (int i = 0; i < outputs.Count; i++)
        {
            TunnelOutput output = outputs[(first + i) % outputs.Count];
            int room = output.CountRoom(stack);
            if (room > 0)
            {
                output.Give(stack, room);
                return true;
            }

            if (mode.IsForced)
                return false;
            if (mode.TakesTurns)
                return true;
        }

        return true;
    }

    private bool Share(List<TunnelOutput> outputs, ItemInstance stack, int first, bool isForced)
    {
        if (_rooms.Length < outputs.Count)
        {
            _rooms = new int[outputs.Count];
            _shares = new int[outputs.Count];
        }

        int open = 0;
        for (int i = 0; i < outputs.Count; i++)
        {
            _shares[i] = 0;
            _rooms[i] = outputs[i].CountRoom(stack);
            if (_rooms[i] > 0)
                open++;
            else if (isForced)
                return false;
        }

        int left = stack.GetCount();
        while (left > 0 && open > 0)
        {
            int each = left / open;
            int extra = left % open;
            for (int i = 0; i < outputs.Count; i++)
            {
                int index = (first + i) % outputs.Count;
                int room = _rooms[index] - _shares[index];
                if (room == 0)
                    continue;
                int share = Math.Min(room, extra-- > 0 ? each + 1 : each);
                _shares[index] += share;
                left -= share;
                if (share == room)
                    open--;
            }
        }

        for (int i = 0; i < outputs.Count; i++)
            if (_shares[i] > 0)
                outputs[i].Give(stack, _shares[i]);
        return true;
    }
}
