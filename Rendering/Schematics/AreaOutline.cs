using System;
using Arc.Api.Client.Rendering;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Kinetics;
using ArcCreate.Rendering.Outlines;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Schematics;

internal static class AreaOutline
{
    internal const int Color = 0x6886C5;
    private const float LineWidth = 1.0f / 16.0f;
    private const float Lift = 1.0f / 128.0f;

    private static readonly StandaloneTexture s_plain = new("special/checkerboard");
    private static readonly StandaloneTexture s_bright = new("special/highlighted_checkerboard");

    internal static AABB GetBox(BoundingBox area)
    {
        return AABB.NewTemp(area.X0, area.Y0, area.Z0, area.X1 + 1.0, area.Y1 + 1.0, area.Z1 + 1.0);
    }

    internal static void Draw(WorldRenderContext context, AABB box, Direction bright)
    {
        using (new OutlineScope(context, box.MinX, box.MinY, box.MinZ))
        {
            BufferBuilder builder = Tesselator.GetInstance().Builder;
            s_plain.Bind();
            builder.Begin();
            builder.SetColor(Color);
            foreach (Direction side in Direction.Values)
                if (side != bright)
                    AddFace(builder, box, side);
            builder.End();
            if (bright != null)
            {
                s_bright.Bind();
                builder.Begin();
                builder.SetColor(Color);
                AddFace(builder, box, bright);
                builder.End();
            }
        }

        BoxOutline.Draw(context, box, Color, LineWidth);
    }

    private static void AddFace(BufferBuilder builder, AABB box, Direction side)
    {
        Direction across = AxisMath.Positive(AxisMath.Across(side.Axis, true));
        Direction along = AxisMath.Positive(AxisMath.Across(side.Axis, false));
        var size = new Vector3d(box.MaxX - box.MinX, box.MaxY - box.MinY, box.MaxZ - box.MinZ);
        float width = (float)GetLength(size, across);
        float height = (float)GetLength(size, along);
        float x = Math.Max(side.StepX, 0) * (float)size.X + side.StepX * Lift;
        float y = Math.Max(side.StepY, 0) * (float)size.Y + side.StepY * Lift;
        float z = Math.Max(side.StepZ, 0) * (float)size.Z + side.StepZ * Lift;
        for (int corner = 0; corner < 4; corner++)
        {
            float u = corner is 1 or 2 ? width : 0.0f;
            float v = (corner >> 1) * height;
            builder.VertexUV(x + across.StepX * u + along.StepX * v, y + across.StepY * u + along.StepY * v,
                z + across.StepZ * u + along.StepZ * v, u, v);
        }
    }

    private static double GetLength(Vector3d size, Direction side)
    {
        return size.X * side.StepX + size.Y * side.StepY + size.Z * side.StepZ;
    }
}
