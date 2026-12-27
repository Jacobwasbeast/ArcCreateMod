using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcCreate.Kinetics;

internal static class LookOrder
{
    internal static Direction[] Find(Entity viewer)
    {
        Vec3 view = viewer.GetViewVector(1.0f);
        Direction[] order = Direction.Values.ToArray();
        System.Array.Sort(order, (first, second) => Match(view, second).CompareTo(Match(view, first)));
        return order;
    }

    private static double Match(Vec3 view, Direction direction)
    {
        return view.X * direction.StepX + view.Y * direction.StepY + view.Z * direction.StepZ;
    }
}
