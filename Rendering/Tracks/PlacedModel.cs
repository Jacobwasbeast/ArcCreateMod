using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Vertex;

namespace ArcCreate.Rendering.Tracks;

internal sealed class PlacedModel
{
    private readonly Vector3d _origin;
    private readonly Vector3d _across;
    private readonly Vector3d _up;
    private readonly Vector3d _along;

    internal PlacedModel(Vector3d from, Vector3d to, Vector3d across, Vector3d offset, double stretch)
    {
        Vector3d step = to - from;
        Vector3d along = step.Normalize();
        _up = along.Cross(across).Normalize();
        _across = _up.Cross(along);
        _along = stretch == 0.0 ? along : step * stretch;
        _origin = from + _across * offset.X + _up * offset.Y + along * offset.Z;
    }

    internal void Record(BufferBuilder builder, JavaBakedModel model)
    {
        if (model == null)
            return;
        var corners = new (float X, float Y, float Z)[4];
        foreach (JavaModelQuad quad in model.Quads)
        {
            for (int i = 0; i < corners.Length; i++)
            {
                float[] corner = quad.Position[i];
                Vector3d placed = _origin + _across * corner[0] + _up * corner[1] + _along * corner[2];
                corners[i] = ((float)placed.X, (float)placed.Y, (float)placed.Z);
            }

            if (!QuadFace.SetNormal(builder, corners))
                continue;
            for (int i = 0; i < corners.Length; i++)
            {
                float u = 0.0f;
                float v = 0.0f;
                JavaBlockModels.SpriteUv(quad, quad.Sprite, i, ref u, ref v);
                builder.VertexUV(corners[i].X, corners[i].Y, corners[i].Z, u, v);
            }
        }
    }
}
