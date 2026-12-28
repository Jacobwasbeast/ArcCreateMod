using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;

namespace ArcCreate.ChainConveyors.Packages;

internal sealed class ChainBoxAim
{
    private const double Reach = 5.5;
    private const double HalfWidth = 0.45;
    private const double HalfHeight = 0.7;

    internal ChainConveyorBlockEntity Conveyor { get; private set; }
    internal BlockPos? Link { get; private set; }
    internal float Position { get; private set; }

    internal void Clear() => Conveyor = null;

    internal void Update(LocalPlayer player)
    {
        Clear();
        Vec3 eye = player.GetEyePosition(1.0f);
        Vec3 view = player.GetViewVector(1.0f);
        Vec3 end = Vec3.NewTemp(eye.X + view.X * Reach, eye.Y + view.Y * Reach, eye.Z + view.Z * Reach);
        foreach (ChainConveyorBlockEntity conveyor in ConveyorIndex.Loaded)
        {
            if (conveyor.Level != player.Level || !conveyor.FitsBlock)
                continue;
            Look(conveyor, conveyor.Boxes.Loop, eye, end);
            foreach (ChainLane lane in conveyor.Boxes.Lanes)
                Look(conveyor, lane, eye, end);
            if (Conveyor != null)
                return;
        }
    }

    private void Look(ChainConveyorBlockEntity conveyor, ChainLane lane, Vec3 eye, Vec3 end)
    {
        foreach (ChainBox box in lane.Boxes)
        {
            if (Conveyor != null)
                return;
            if (ChainBoxMotions.Find(box) is not { } motion || !IsHit(motion.Target, eye, end))
                continue;
            Conveyor = conveyor;
            Link = lane.Link;
            Position = box.Position;
        }
    }

    private static bool IsHit(Vector3d target, Vec3 eye, Vec3 end)
    {
        return AABB.NewTemp(target.X - HalfWidth, target.Y - HalfHeight, target.Z - HalfWidth, target.X + HalfWidth,
            target.Y + HalfHeight, target.Z + HalfWidth).Clip(eye, end) != null;
    }
}
