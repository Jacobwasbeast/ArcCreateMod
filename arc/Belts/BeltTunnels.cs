using System;
using ArcCreate.Logistics.Tunnels;
using ConsolesForever.Core;

namespace ArcCreate.Belts;

internal static class BeltTunnels
{
    private const float StopDepth = 0.99f;

    internal static event Action<TunnelBlockEntity, int> Passed;

    internal static bool Stops(BeltBlockEntity belt, BeltItem item, float next, bool forward)
    {
        if (belt.Path.Slope != BeltSlope.Horizontal)
            return false;
        int from = (int)Math.Floor(item.Position);
        int to = (int)Math.Floor(next);
        if (!forward && next == 0.0f)
            to = -1;
        if (from == to)
            return false;
        TunnelBlockEntity entered = Find(belt, to);
        int count = item.Stack.GetCount();
        TunnelPass pass = entered?.Enter(belt, item) ?? TunnelPass.Through;
        if (pass == TunnelPass.Blocked)
        {
            item.StopAt(forward ? from + StopDepth : from + 1.0f - StopDepth);
            return true;
        }

        if (pass == TunnelPass.Taken)
            belt.MarkItemsChanged();
        Direction movement = belt.MovementFacing;
        Find(belt, from)?.Flap(movement, false);
        entered?.Flap(movement.GetOpposite(), true);
        if (entered != null)
            Passed?.Invoke(entered, count);
        return pass == TunnelPass.Taken;
    }

    internal static BrassTunnelBlockEntity FindDistributor(BeltBlockEntity belt, int segment)
    {
        return Find(belt, segment) is BrassTunnelBlockEntity { Distributes: true } tunnel ? tunnel : null;
    }

    internal static TunnelBlockEntity Find(BeltBlockEntity belt, int segment)
    {
        return belt.Level.GetBlockEntity(belt.GetSegmentPos(segment).Above()) as TunnelBlockEntity;
    }
}
