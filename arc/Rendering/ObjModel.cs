using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Arc.Api.Client.Models;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Textures;

namespace ArcCreate.Rendering;

internal static class ObjModel
{
    private const float ModelSize = 16.0f;
    private const float Centre = 0.5f;

    internal static List<JavaModelQuad> Read(Stream stream, IIconRegister atlas,
        IReadOnlyDictionary<string, string> textures, float scale)
    {
        var positions = new List<float[]>();
        var uvs = new List<float[]>();
        var mesh = new MeshBuilder();
        TextureAtlasSprite sprite = null;
        using var reader = new StreamReader(stream);
        while (reader.ReadLine() is string line)
        {
            string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2)
                continue;
            switch (parts[0])
            {
                case "v":
                    positions.Add(Array.ConvertAll(Numbers(parts), at => (at - Centre) * scale + Centre));
                    break;
                case "vt":
                    uvs.Add(Numbers(parts));
                    break;
                case "usemtl":
                    sprite = atlas.RegisterIcon(textures[parts[1]]);
                    break;
                case "f":
                    AddFace(mesh, sprite, parts, positions, uvs);
                    break;
            }
        }

        return mesh.Build();
    }

    private static void AddFace(MeshBuilder mesh, TextureAtlasSprite sprite, string[] parts, List<float[]> positions,
        List<float[]> uvs)
    {
        ModelVertex last = Vertex(parts[^1], positions, uvs);
        ModelVertex fourth = parts.Length > 4 ? Vertex(parts[4], positions, uvs) : last;
        mesh.AddQuad(sprite, Vertex(parts[1], positions, uvs), Vertex(parts[2], positions, uvs),
            Vertex(parts[3], positions, uvs), fourth);
    }

    private static ModelVertex Vertex(string corner, List<float[]> positions, List<float[]> uvs)
    {
        string[] indices = corner.Split('/');
        float[] position = positions[int.Parse(indices[0], CultureInfo.InvariantCulture) - 1];
        float[] uv = uvs[int.Parse(indices[1], CultureInfo.InvariantCulture) - 1];
        return new ModelVertex(position[0] * ModelSize, position[1] * ModelSize, position[2] * ModelSize,
            uv[0] * ModelSize, (1.0f - uv[1]) * ModelSize);
    }

    private static float[] Numbers(string[] parts)
    {
        var numbers = new float[parts.Length - 1];
        for (int i = 0; i < numbers.Length; i++)
            numbers[i] = float.Parse(parts[i + 1], CultureInfo.InvariantCulture);
        return numbers;
    }
}
