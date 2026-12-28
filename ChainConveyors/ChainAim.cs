using System;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;

namespace ArcCreate.ChainConveyors;

internal sealed class ChainAim
{
    private const double BuilderReach = 6.0;
    private const double Reach = 5.5;
    private const float StopAngle = 45.0f;

    private static readonly AABB s_wheel = AABB.NewPermanent(-0.5, 0.0, -0.5, 1.5, 0.875, 1.5);

    internal ChainConveyorBlockEntity Conveyor { get; private set; }
    internal ChainLink Link { get; private set; }
    internal float Position { get; private set; }

    internal void Clear()
    {
        Conveyor = null;
        Link = null;
    }

    internal void Update(LocalPlayer player, bool findsLinks, bool findsWheels, ChainTravel ridden)
    {
        Clear();
        Vec3 eye = player.GetEyePosition(1.0f);
        Vec3 view = player.GetViewVector(1.0f);
        double reach = player.Abilities.Instabuild ? BuilderReach : Reach;
        HitResult hit = player.Pick(reach - 1.0, 1.0f);
        double nearest = hit == null || hit.Type == HitResultType.Miss ? reach : hit.Location.DistanceTo(eye);
        foreach (ChainConveyorBlockEntity conveyor in ConveyorIndex.Loaded)
        {
            if (conveyor.Level != player.Level || !conveyor.FitsBlock)
                continue;
            bool isRidden = ridden?.Conveyor == conveyor.Pos;
            if (findsWheels && (!isRidden || ridden.Link != null))
                AimAtWheel(conveyor, eye, view, ref nearest);
            if (!findsLinks)
                continue;
            foreach (ChainLink link in conveyor.Links)
                if (!(isRidden && ridden.Link == link.Offset) && link.FindHit(eye, view, nearest) is { } distance)
                {
                    nearest = distance;
                    Aim(conveyor, link, link.GetStop(GetPoint(eye, view, distance)));
                }
        }
    }

    private void AimAtWheel(ChainConveyorBlockEntity conveyor, Vec3 eye, Vec3 view, ref double nearest)
    {
        HitResult hit = s_wheel.Move(conveyor.Pos).Clip(eye, GetPoint(eye, view, nearest));
        if (hit == null)
            return;
        nearest = hit.Location.DistanceTo(eye);
        float angle = LoopAngle.Of(hit.Location.X - conveyor.Pos.X - 0.5, hit.Location.Z - conveyor.Pos.Z - 0.5);
        Aim(conveyor, null, MathF.Floor(LoopAngle.Wrap(angle) / StopAngle + 0.5f) * StopAngle);
    }

    private void Aim(ChainConveyorBlockEntity conveyor, ChainLink link, float position)
    {
        Conveyor = conveyor;
        Link = link;
        Position = position;
    }

    private static Vec3 GetPoint(Vec3 eye, Vec3 view, double distance)
    {
        return Vec3.NewTemp(eye.X + view.X * distance, eye.Y + view.Y * distance, eye.Z + view.Z * distance);
    }
}
