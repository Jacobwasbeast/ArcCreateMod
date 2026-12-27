using System;
using System.Collections.Generic;
using System.Text;
using ArcCreate.Decoration.Copycats;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Packs;
using ConsolesForever.Util.Io;

namespace ArcCreate.Rendering.Copycats;

internal static class MaterialModels
{
    private const int FirstBlock = 1;
    private const int LastBlock = 0xFFF;

    internal static void Load(IIconRegister icons)
    {
        var files = new Dictionary<string, JsonValue>();
        var baked = new Dictionary<(string Model, int X, int Y, bool IsLocked), JavaBakedModel>();
        for (int id = FirstBlock; id <= LastBlock; id++)
        {
            if (!Block.ExistsWithId(id))
                continue;
            Block block = Block.ById(id);
            if (block.JavaModel || !CopycatMaterials.MayFill(block))
                continue;
            foreach (BlockState state in block.StateDefinition.States)
                if (state != null)
                    Bake(state, icons, files, baked);
        }
    }

    private static void Bake(BlockState state, IIconRegister icons, Dictionary<string, JsonValue> files,
        Dictionary<(string, int, int, bool), JavaBakedModel> baked)
    {
        var identity = new BlockIdentity();
        state.GetBlock().GetIdentity(state, identity);
        if (!files.TryGetValue(identity.Name, out JsonValue file))
        {
            file = Read(identity.Name);
            files.Add(identity.Name, file);
        }

        if (file == null)
            return;
        var parts = new List<JavaBakedModel>();
        if (JavaData.JsonMember(file, "variants") is { } variants)
            foreach (KeyValuePair<string, JsonValue> variant in variants.Members)
                if (parts.Count == 0 && Matches(variant.Key, identity))
                    parts.Add(Bake(variant.Value, icons, baked));
        if (JavaData.JsonMember(file, "multipart") is { } cases)
            foreach (JsonValue part in cases.Items)
                if (Matches(JavaData.JsonMember(part, "when"), identity))
                    parts.Add(Bake(JavaData.JsonMember(part, "apply"), icons, baked));
        if (parts.Count != 0)
            JavaBlockModels.SetVariant(state, Join(parts));
    }

    private static JavaBakedModel Join(List<JavaBakedModel> parts)
    {
        if (parts.Count == 1)
            return parts[0];
        var joined = new JavaBakedModel
        {
            Particle = parts[0].Particle, Sprite = parts[0].Sprite, AmbientOcclusion = parts[0].AmbientOcclusion
        };
        foreach (JavaBakedModel part in parts)
            joined.Quads.AddRange(part.Quads);
        return joined;
    }

    private static JavaBakedModel Bake(JsonValue apply, IIconRegister icons,
        Dictionary<(string, int, int, bool), JavaBakedModel> baked)
    {
        JsonValue choice = apply.Type == JsonValueType.Array ? apply.Items[0] : apply;
        var key = (JavaData.JsonString(choice, "model"), (int)JavaData.JsonNumber(choice, "x", 0.0),
            (int)JavaData.JsonNumber(choice, "y", 0.0), JavaData.JsonBool(choice, "uvlock", false));
        if (baked.TryGetValue(key, out JavaBakedModel model))
            return model;
        model = JavaBlockModels.BakeModel(new ResourceLocation(key.Item1), icons, key.Item2, key.Item3, key.Item4);
        baked.Add(key, model);
        return model;
    }

    private static bool Matches(string variant, BlockIdentity identity)
    {
        foreach (string term in variant.Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            int equals = term.IndexOf('=');
            if (equals >= 0 && identity.Get(term[..equals]) != term[(equals + 1)..])
                return false;
        }

        return true;
    }

    private static bool Matches(JsonValue when, BlockIdentity identity)
    {
        if (when == null)
            return true;
        if (JavaData.JsonMember(when, "OR") is { } choices)
        {
            foreach (JsonValue choice in choices.Items)
                if (Matches(choice, identity))
                    return true;
            return false;
        }

        foreach (KeyValuePair<string, JsonValue> term in when.Members)
            if (Array.IndexOf(term.Value.Text.Split('|'), identity.Get(term.Key)) < 0)
                return false;
        return true;
    }

    private static JsonValue Read(string name)
    {
        var bytes = new List<byte>();
        var file = new JsonValue();
        return JavaResourcePack.JavaAssetRead(new ResourceLocation(name).FileKey("blockstates", ".json"), bytes,
                   true) && Json.JsonParse(Encoding.UTF8.GetString(bytes.ToArray()), file)
            ? file
            : null;
    }
}
