using System;
using System.Collections.Generic;
using System.IO;
using Arc.Api.Client.Models;
using Arc.Api.Util;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Packs;
using ConsolesForever.Util.Io;

namespace ArcCreate.Rendering;

internal static class ObjModels
{
    private const string Loader = "neoforge:obj";
    private const string Library = "mtllib ";
    private const string WheelModel = "block/water_wheel/";
    private const float WheelItemScale = 0.8f;

    private static readonly Identifier s_wheelItem = new(CreateMod.Id, "item/water_wheel");

    private static readonly Dictionary<string, string> s_wheelWood = new()
    {
        ["log"] = "block/spruce_log",
        ["planks"] = "block/spruce_planks"
    };

    internal static void Load(ModelLoadingContext context)
    {
        context.ModifyAfterBake((variant, atlas, model) =>
        {
            if (variant.Id.GetNamespace() == CreateMod.Id && model.Quads.Count == 0)
                Fill(context, atlas, variant.Id, model);
            return model;
        });
    }

    private static void Fill(ModelLoadingContext context, IIconRegister atlas, Identifier id, JavaBakedModel model)
    {
        var textures = new Dictionary<string, string>();
        string file = null;
        for (Identifier at = id; at != null;)
        {
            JsonValue json = context.LoadModel(at);
            if (json == null)
                break;
            if (at.GetPath().StartsWith(WheelModel, StringComparison.Ordinal))
                AddTextures(textures, s_wheelWood);
            if (JavaData.JsonMember(json, "textures") is { } named)
                foreach (KeyValuePair<string, JsonValue> texture in named.Members)
                    textures.TryAdd(texture.Key, texture.Value.Text);
            if (file == null && JavaData.JsonString(json, "loader") == Loader)
                file = JavaData.JsonString(json, "model");
            string parent = JavaData.JsonString(json, "parent");
            at = parent.Length == 0 ? null : new Identifier(parent);
        }

        if (file == null)
            return;
        List<string> lines = ReadLines(context, file);
        model.Quads = ObjModel.Read(lines, atlas, ReadMaterials(context, file, lines, textures),
            id == s_wheelItem ? WheelItemScale : 1.0f);
    }

    private static void AddTextures(Dictionary<string, string> textures, Dictionary<string, string> added)
    {
        foreach (KeyValuePair<string, string> texture in added)
            textures.TryAdd(texture.Key, texture.Value);
    }

    private static Dictionary<string, string> ReadMaterials(ModelLoadingContext context, string file,
        List<string> lines, Dictionary<string, string> textures)
    {
        string folder = file.Substring(0, file.LastIndexOf('/') + 1);
        string library = lines.Find(line => line.StartsWith(Library, StringComparison.Ordinal));
        var materials = new Dictionary<string, string>();
        string material = null;
        foreach (string line in ReadLines(context, folder + library.Substring(Library.Length)))
        {
            string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2)
                continue;
            if (parts[0] == "newmtl")
                material = parts[1];
            else if (parts[0] == "map_Kd")
                materials[material] = Resolve(textures, parts[1]);
        }

        return materials;
    }

    private static string Resolve(Dictionary<string, string> textures, string name)
    {
        while (name.StartsWith('#'))
            name = textures[name.Substring(1)];
        return new Identifier(name).ToString();
    }

    private static List<string> ReadLines(ModelLoadingContext context, string file)
    {
        var lines = new List<string>();
        using var reader = new StreamReader(context.Resources.GetResource(new Identifier(file)).GetInputStream());
        while (reader.ReadLine() is string line)
            lines.Add(line);
        return lines;
    }
}
