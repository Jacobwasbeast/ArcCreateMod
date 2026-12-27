using System;
using ConsolesForever.Client.Models;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Copycats;

internal sealed class QuadCrop
{
    private const float Smallest = 1.0e-4f;

    private readonly float[] _min;
    private readonly float[] _max;
    private readonly float[] _move;
    private readonly Direction[] _skipped;

    internal QuadCrop(float[] min, float[] max, float[] move, params Direction[] skipped)
    {
        _min = min;
        _max = max;
        _move = move;
        _skipped = skipped;
    }

    internal JavaModelQuad Cut(JavaModelQuad quad)
    {
        foreach (Direction face in _skipped)
            if (face.Data3D == quad.Face)
                return null;
        JavaModelQuad cut = QuadCopy.Make(quad, quad.Sprite);
        cut.Position = new[] { new float[3], new float[3], new float[3], new float[3] };
        for (int vertex = 0; vertex < cut.Position.Length; vertex++)
            for (int axis = 0; axis < cut.Position[vertex].Length; axis++)
                cut.Position[vertex][axis] = Math.Clamp(quad.Position[vertex][axis], _min[axis], _max[axis]);
        if (GetDistance(cut.Position[1], cut.Position[0]) < Smallest ||
            GetDistance(cut.Position[3], cut.Position[0]) < Smallest)
            return null;
        ShiftTexture(quad, cut);
        foreach (float[] position in cut.Position)
            for (int axis = 0; axis < position.Length; axis++)
                position[axis] += _move[axis];
        return cut;
    }

    private static void ShiftTexture(JavaModelQuad quad, JavaModelQuad cut)
    {
        int uEnd = 3;
        int vEnd = 1;
        float uScale = GetScale(quad, uEnd, 0);
        float vScale = GetScale(quad, vEnd, 1);
        if (uScale == 0.0f)
        {
            uEnd = 1;
            vEnd = 3;
            uScale = GetScale(quad, uEnd, 0);
            vScale = GetScale(quad, vEnd, 1);
        }

        float uTotal = 0.0f;
        float vTotal = 0.0f;
        for (int vertex = 0; vertex < cut.Uv.Length; vertex++)
        {
            cut.Uv[vertex][0] += GetShift(quad, cut, vertex, uEnd) * uScale;
            cut.Uv[vertex][1] += GetShift(quad, cut, vertex, vEnd) * vScale;
            uTotal += cut.Uv[vertex][0];
            vTotal += cut.Uv[vertex][1];
        }

        cut.UvCentre[0] = uTotal / cut.Uv.Length;
        cut.UvCentre[1] = vTotal / cut.Uv.Length;
    }

    private static float GetScale(JavaModelQuad quad, int end, int component)
    {
        return MathF.Round((quad.Uv[end][component] - quad.Uv[0][component]) /
                           GetDistance(quad.Position[end], quad.Position[0]));
    }

    private static float GetShift(JavaModelQuad quad, JavaModelQuad cut, int vertex, int end)
    {
        float length = GetDistance(quad.Position[end], quad.Position[0]);
        float shift = 0.0f;
        for (int axis = 0; axis < quad.Position[vertex].Length; axis++)
            shift += (quad.Position[end][axis] - quad.Position[0][axis]) / length *
                     (cut.Position[vertex][axis] - quad.Position[vertex][axis]);
        return shift;
    }

    private static float GetDistance(float[] first, float[] second)
    {
        float x = first[0] - second[0];
        float y = first[1] - second[1];
        float z = first[2] - second[2];
        return MathF.Sqrt(x * x + y * y + z * z);
    }
}
