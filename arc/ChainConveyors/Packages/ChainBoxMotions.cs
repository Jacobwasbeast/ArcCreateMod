using System.Collections.Generic;
using Arc.Api.Client.Event.Lifecycle;

namespace ArcCreate.ChainConveyors.Packages;

internal static class ChainBoxMotions
{
    private const int Lifetime = 30;

    private static readonly Dictionary<int, ChainBoxMotion> s_motions = new();
    private static readonly List<int> s_expired = new();
    private static int s_ticks;

    internal static void Register()
    {
        ClientTickEvents.EndClientTick.Register(game =>
        {
            if (!game.AppPaused)
                Expire();
        });
    }

    internal static ChainBoxMotion Find(ChainBox box) => s_motions.GetValueOrDefault(box.Id);

    internal static void Follow(ChainConveyorBlockEntity conveyor)
    {
        Follow(conveyor, conveyor.Boxes.Loop);
        foreach (ChainLane lane in conveyor.Boxes.Lanes)
            Follow(conveyor, lane);
    }

    private static void Follow(ChainConveyorBlockEntity conveyor, ChainLane lane)
    {
        foreach (ChainBox box in lane.Boxes)
        {
            if (conveyor.Boxes.FindPoint(box.Position, lane.Link) is not { } point)
                continue;
            float yaw = conveyor.Boxes.GetYaw(box, lane.Link);
            if (Find(box) is not { } motion)
                s_motions[box.Id] = motion = new ChainBoxMotion(point, yaw);
            else if (motion.LastTick != s_ticks)
                motion.Tick(point, yaw);
            motion.IsFlipped = conveyor.IsReversed;
            motion.LastTick = s_ticks;
        }
    }

    private static void Expire()
    {
        s_ticks++;
        if (s_motions.Count == 0)
            return;
        foreach (KeyValuePair<int, ChainBoxMotion> entry in s_motions)
            if (s_ticks - entry.Value.LastTick > Lifetime)
                s_expired.Add(entry.Key);
        foreach (int id in s_expired)
            s_motions.Remove(id);
        s_expired.Clear();
    }
}
