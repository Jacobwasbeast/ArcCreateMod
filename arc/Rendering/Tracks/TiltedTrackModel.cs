using System;
using System.Collections.Generic;
using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Client.Models;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Tracks;

internal sealed class TiltedTrackModel : ContextualBlockModel
{
    private const double RightAngle = 90.0;
    private const double HalfTurn = 180.0;

    private static readonly Vector3d s_drop = new(0.0, -0.25, 0.0);
    private static readonly Vector3d s_diagonalPivot = new((Math.Sqrt(2.0) - 1.0) / 2.0, 0.0, 0.0);

    private readonly double _yaw;

    internal TiltedTrackModel(JavaBakedModel model, double yaw) : base(model)
    {
        _yaw = yaw;
    }

    protected override void EmitQuads(BlockModelContext context, List<JavaModelQuad> quads)
    {
        if (BlockEntityRenderData.Get(context.View, context.Pos) is not double angle)
        {
            quads.AddRange(Quads);
            return;
        }

        foreach (JavaModelQuad quad in Quads)
        {
            JavaModelQuad tilted = QuadCopy.Make(quad, quad.Sprite);
            tilted.AxisAligned = false;
            tilted.Position = Array.ConvertAll(quad.Position, corner => Tilt(corner, angle));
            quads.Add(tilted);
        }
    }

    private float[] Tilt(float[] corner, double angle)
    {
        Vector3d pivot = _yaw % RightAngle == 0.0 ? Vector3d.Zero : s_diagonalPivot;
        Vector3d point = (new Vector3d(corner[0], corner[1], corner[2]) + s_drop)
            .RotateAroundCentre(_yaw, DirectionAxis.Y);
        point = (point + pivot).Rotate(Math.Abs(angle), DirectionAxis.Z) - pivot;
        point = point.RotateAroundCentre(angle < 0.0 ? HalfTurn - _yaw : -_yaw, DirectionAxis.Y) - s_drop;
        return new[] { (float)point.X, (float)point.Y, (float)point.Z };
    }
}
