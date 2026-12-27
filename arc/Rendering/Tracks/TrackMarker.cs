using System;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Targets;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Tracks;

internal static class TrackMarker
{
    private const float DegreesPerRadian = 180.0f / MathF.PI;
    private const float QuarterTurn = 90.0f;
    private const float HalfTurn = 180.0f;
    private const float SlopeLift = 7.0f / 16.0f;
    private const float SlopeShift = 2.5f / 16.0f;
    private const float CurveDrop = 4.0f / 16.0f;

    internal static void Draw(SpinningPart part, Level level, TrackPick pick, float x, float y, float z,
        float scale = 1.0f)
    {
        BlockState state = level.GetBlockState(pick.Pos);
        if (!TrackBlock.Is(state))
            return;
        var joint = level.GetBlockEntity(pick.Pos) as JointTrackBlockEntity;
        Curve curve = pick.CurveTarget is { } target ? joint?.FindCurve(target) : null;
        if (pick.CurveTarget != null && curve == null)
            return;
        BlockLight.Use(level, pick.Pos);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + 0.5f, y + 0.5f, z + 0.5f);
        if (curve != null)
            MoveToCurve(curve.Shape, pick);
        else
            MoveToPiece(TrackBlock.ShapeOf(state), pick, joint);
        GlStateManager.Translatef(0.0f, -0.5f, 0.0f);
        GlStateManager.Scalef(scale, scale, scale);
        GlStateManager.Translatef(0.0f, 0.5f, 0.0f);
        part.DrawHere(Direction.UP);
        GlStateManager.PopMatrix();
    }

    private static void MoveToCurve(CurveShape shape, TrackPick pick)
    {
        CurvePoint point = shape.GetPoint(shape.GetSegmentStart(pick.Segment + 1));
        Vector3d offset = point.Position - Vector3d.CornerOf(pick.Pos);
        GlStateManager.Translatef((float)offset.X - 0.5f, (float)offset.Y - CurveDrop, (float)offset.Z - 0.5f);
        Face(point.Along);
        GlStateManager.Translatef(0.0f, CurveDrop, 0.0f);
        if (!pick.IsForward)
            GlStateManager.Rotatef(HalfTurn, 0.0f, 1.0f, 0.0f);
    }

    private static void MoveToPiece(TrackShape shape, TrackPick pick, JointTrackBlockEntity joint)
    {
        float side = pick.IsForward ? 1.0f : -1.0f;
        Face(shape.Axes[0] * side);
        if (shape.IsSlope)
            GlStateManager.Translatef(0.0f, SlopeLift, SlopeShift * side);
        if (joint?.Tilt.Angle is not { } angle)
            return;
        double lift = 0.0;
        foreach (Curve curve in joint.Curves)
            lift += curve.First.Start.Y - pick.Pos.Y;
        GlStateManager.Rotatef((float)-angle * side, 1.0f, 0.0f, 0.0f);
        GlStateManager.Translatef(0.0f, (float)lift / 2.0f, 0.0f);
    }

    private static void Face(Vector3d along)
    {
        float level = MathF.Sqrt((float)(along.X * along.X + along.Z * along.Z));
        GlStateManager.Rotatef(MathF.Atan2((float)along.X, (float)along.Z) * DegreesPerRadian, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(MathF.Atan2(level, (float)along.Y) * DegreesPerRadian - QuarterTurn, 1.0f, 0.0f, 0.0f);
    }
}
