using System;
using System.Collections.Generic;
using Arc.Api.Client.Models;
using Arc.Api.Util;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class SpinningPart
{
    private const int NoList = -1;
    private readonly Identifier _model;
    private readonly Direction _forward;
    private readonly int[] _lists = { NoList, NoList, NoList, NoList, NoList, NoList };
    private int _loaded;

    internal SpinningPart(string model, Direction forward)
    {
        _model = new Identifier(CreateMod.Id, model);
        _forward = forward;
    }

    internal static int Loads { get; private set; }

    internal static void Reload() => Loads++;

    internal void Request(ModelLoadingContext context) => context.AddModel(_model);

    internal void Draw(float x, float y, float z, Direction towards, DirectionAxis axis, float degrees)
    {
        int list = GetList(towards);
        if (list == NoList)
            return;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + 0.5f, y + 0.5f, z + 0.5f);
        GlStateManager.Rotatef(degrees, axis == DirectionAxis.X ? 1.0f : 0.0f, axis == DirectionAxis.Y ? 1.0f : 0.0f,
            axis == DirectionAxis.Z ? 1.0f : 0.0f);
        GlStateManager.CallList(list);
        GlStateManager.PopMatrix();
    }

    private int GetList(Direction towards)
    {
        if (_loaded != Loads)
        {
            _loaded = Loads;
            for (int i = 0; i < _lists.Length; i++)
            {
                if (_lists[i] != NoList)
                    GlStateManager.DeleteLists(_lists[i], 1);
                _lists[i] = NoList;
            }
        }

        if (_lists[towards.Data3D] == NoList && ModelLoadingRegistry.GetModel(_model) is JavaBakedModel model)
            _lists[towards.Data3D] = Record(model.Quads, towards);
        return _lists[towards.Data3D];
    }

    private int Record(List<JavaModelQuad> quads, Direction towards)
    {
        int list = GlStateManager.GenLists(1);
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        GlStateManager.NewList(list, 0);
        builder.Begin();
        foreach (JavaModelQuad quad in quads)
            AddQuad(builder, quad, towards);
        builder.End();
        GlStateManager.EndList(list);
        return list;
    }

    private void AddQuad(BufferBuilder builder, JavaModelQuad quad, Direction towards)
    {
        var corners = new (float X, float Y, float Z)[4];
        for (int i = 0; i < corners.Length; i++)
        {
            float[] corner = quad.Position[i];
            corners[i] = Turn((corner[0] - 0.5f, corner[1] - 0.5f, corner[2] - 0.5f), towards);
        }

        (float X, float Y, float Z) a = Subtract(corners[2], corners[0]);
        (float X, float Y, float Z) b = Subtract(corners[3], corners[1]);
        float normalX = a.Y * b.Z - a.Z * b.Y;
        float normalY = a.Z * b.X - a.X * b.Z;
        float normalZ = a.X * b.Y - a.Y * b.X;
        float length = MathF.Sqrt(normalX * normalX + normalY * normalY + normalZ * normalZ);
        if (length == 0.0f)
            return;
        builder.SetNormal(normalX / length, normalY / length, normalZ / length);
        for (int i = 0; i < corners.Length; i++)
        {
            float u = 0.0f;
            float v = 0.0f;
            JavaBlockModels.SpriteUv(quad, quad.Sprite, i, ref u, ref v);
            builder.VertexUV(corners[i].X, corners[i].Y, corners[i].Z, u, v);
        }
    }

    private (float X, float Y, float Z) Turn((float X, float Y, float Z) point, Direction towards)
    {
        if (towards == _forward)
            return point;
        if (towards == _forward.GetOpposite())
            return _forward.Axis == DirectionAxis.Y ? (point.X, -point.Y, -point.Z) : (-point.X, point.Y, -point.Z);
        float axisX = _forward.StepY * towards.StepZ - _forward.StepZ * towards.StepY;
        float axisY = _forward.StepZ * towards.StepX - _forward.StepX * towards.StepZ;
        float axisZ = _forward.StepX * towards.StepY - _forward.StepY * towards.StepX;
        float along = axisX * point.X + axisY * point.Y + axisZ * point.Z;
        return (axisY * point.Z - axisZ * point.Y + axisX * along, axisZ * point.X - axisX * point.Z + axisY * along,
            axisX * point.Y - axisY * point.X + axisZ * along);
    }

    private static (float X, float Y, float Z) Subtract((float X, float Y, float Z) a, (float X, float Y, float Z) b)
    {
        return (a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    }
}
