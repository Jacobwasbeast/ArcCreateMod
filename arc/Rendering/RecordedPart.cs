using System;
using System.Collections.Generic;
using Arc.Api.Client.Models;
using Arc.Api.Util;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;

namespace ArcCreate.Rendering;

internal abstract class RecordedPart
{
    protected const int NoList = -1;
    private static int s_loads;
    private readonly Identifier _model;
    private readonly int[] _lists;
    private int _loaded;

    protected RecordedPart(string model, int lists)
    {
        _model = new Identifier(CreateMod.Id, model);
        _lists = new int[lists];
        Array.Fill(_lists, NoList);
    }

    internal static void Reload() => s_loads++;

    internal void Request(ModelLoadingContext context) => context.AddModel(_model);

    protected abstract (float X, float Y, float Z) Turn((float X, float Y, float Z) point, int list);

    protected abstract (float U, float V) GetUv(JavaModelQuad quad, int corner);

    protected int GetList(int index)
    {
        if (_loaded != s_loads)
        {
            _loaded = s_loads;
            for (int i = 0; i < _lists.Length; i++)
            {
                if (_lists[i] != NoList)
                    GlStateManager.DeleteLists(_lists[i], 1);
                _lists[i] = NoList;
            }
        }

        if (_lists[index] == NoList && ModelLoadingRegistry.GetModel(_model) is JavaBakedModel model)
            _lists[index] = Record(model.Quads, index);
        return _lists[index];
    }

    private int Record(List<JavaModelQuad> quads, int index)
    {
        int list = GlStateManager.GenLists(1);
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        GlStateManager.NewList(list, 0);
        builder.Begin();
        foreach (JavaModelQuad quad in quads)
            AddQuad(builder, quad, index);
        builder.End();
        GlStateManager.EndList(list);
        return list;
    }

    private void AddQuad(BufferBuilder builder, JavaModelQuad quad, int index)
    {
        var corners = new (float X, float Y, float Z)[4];
        for (int i = 0; i < corners.Length; i++)
        {
            float[] corner = quad.Position[i];
            corners[i] = Turn((corner[0] - 0.5f, corner[1] - 0.5f, corner[2] - 0.5f), index);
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
            (float u, float v) = GetUv(quad, i);
            builder.VertexUV(corners[i].X, corners[i].Y, corners[i].Z, u, v);
        }
    }

    private static (float X, float Y, float Z) Subtract((float X, float Y, float Z) a, (float X, float Y, float Z) b)
    {
        return (a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    }
}
