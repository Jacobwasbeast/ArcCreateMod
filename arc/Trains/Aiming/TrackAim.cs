using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Trains.Aiming;

internal sealed class TrackAim
{
    private const double RailLift = 2.0 / 16.0;
    private const double CellsPerStep = 0.5;

    private static readonly TrackAim[] s_all = { new(), new(), new(), new() };

    internal HitResult Hit { get; private set; }
    internal CurveHit Curve { get; private set; }

    internal static TrackAim Of(LocalPlayer player) => s_all[player.UserIndex];

    internal static void Forget(int pad) => s_all[pad] = new TrackAim();

    internal static void Pick(Minecraft game, Entity camera, float partialTick)
    {
        if (camera is not LocalPlayer { UserIndex: >= 0 } player || game.Level == null)
            return;
        Vec3 eye = camera.GetEyePosition(partialTick);
        Vec3 view = camera.GetViewVector(partialTick);
        double reach = game.GameMode.GetPickRange();
        if (game.HitResult is { Type: not HitResultType.Miss } hit)
            reach = hit.Location.DistanceTo(eye);
        var from = new Vector3d(eye.X, eye.Y, eye.Z);
        var along = new Vector3d(view.X, view.Y, view.Z);
        if (FindWide(game.Level, from, along, ref reach) is { } wide)
            game.HitResult = new HitResult(HitResultType.Block, ToVec3(from + along * reach), Direction.UP, wide);
        TrackAim aim = s_all[player.UserIndex];
        aim.Curve = FindCurve(game.Level, from, along, ref reach);
        if (aim.Curve is { Location: var location })
            game.HitResult = new HitResult(HitResultType.Miss, ToVec3(location), Direction.UP, location.ToBlockPos());
        aim.Hit = game.HitResult;
    }

    private static BlockPos? FindWide(Level level, Vector3d from, Vector3d along, ref double reach)
    {
        BlockPos? found = null;
        BlockPos? visited = null;
        for (double at = 0.0; at <= reach; at += CellsPerStep)
        {
            BlockPos cell = (from + along * at).ToBlockPos();
            if (cell.Equals(visited))
                continue;
            visited = cell;
            for (int x = -1; x <= 1; x++)
            for (int z = -1; z <= 1; z++)
            {
                BlockPos pos = cell.Offset(x, 0, z);
                BlockState state = level.GetBlockState(pos);
                if (state.GetBlock() is not IWideBlock block)
                    continue;
                Vector3d start = from - Vector3d.CornerOf(pos);
                foreach (TiltedBox box in block.GetWideBoxes(state))
                    if (box.FindEntry(start, start + along * reach) is { } share && share < 1.0)
                    {
                        reach *= share;
                        found = pos;
                    }
            }
        }

        return found;
    }

    private static CurveHit FindCurve(Level level, Vector3d from, Vector3d along, ref double reach)
    {
        CurveHit found = null;
        foreach (JointTrackBlockEntity joint in JointIndex.Loaded)
        {
            if (joint.Level != level || joint.IsRemoved())
                continue;
            foreach (Curve curve in joint.Curves)
                if (curve.IsPrimary)
                    found = FindSegment(joint, curve, from, along, ref reach) ?? found;
        }

        return found;
    }

    private static CurveHit FindSegment(JointTrackBlockEntity joint, Curve curve, Vector3d from, Vector3d along,
        ref double reach)
    {
        CurveShape shape = curve.Shape;
        Vec3 start = ToVec3(from);
        if (!shape.Bounds.Contains(start) && shape.Bounds.Clip(start, ToVec3(from + along * reach)) == null)
            return null;
        CurveHit found = null;
        for (int segment = 0; segment <= shape.Segments - 2; segment++)
        {
            TiltedBox box = MakeBox(shape, segment);
            if (box.FindEntry(from, from + along * reach) is not { } share || share >= 1.0)
                continue;
            reach *= share;
            found = new CurveHit(joint, curve, segment, box, box.Centre);
        }

        return found;
    }

    private static TiltedBox MakeBox(CurveShape shape, int segment)
    {
        Vector3d from = shape.GetPosition(shape.GetSegmentStart(segment));
        Vector3d to = shape.GetPosition(shape.GetSegmentStart(segment + 2));
        CurvePoint middle = shape.GetPoint(shape.GetSegmentStart(segment + 1));
        return new TiltedBox((from + to) * 0.5 + middle.Up * RailLift, middle.Along, middle.Up,
            new Vector3d(TrackBoxes.HalfWidth, TrackBoxes.HalfHeight, 0.5));
    }

    private static Vec3 ToVec3(Vector3d point) => Vec3.NewTemp(point.X, point.Y, point.Z);
}
