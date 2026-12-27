using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs.Golems;
using ConsolesForever.Packs;
using ConsolesForever.Util.Io;

namespace ArcCreate.Rendering.Hats;

internal sealed class HatFit
{
    private const string Folder = "train_hat_info";
    private const float Pixel = 0.0625f;
    private const float HeadSize = 8.0f;

    private static readonly HatFit s_plain = new(0.0f, 0.0f, 0.0f, 1.0f);
    private static readonly HatFit s_pumpkin = new(0.0f, -3.0f, 0.0f, 1.18f);
    private static readonly Dictionary<ulong, HatFit> s_fits = new();

    private readonly float _x;
    private readonly float _y;
    private readonly float _z;
    private readonly float _scale;

    private HatFit(float x, float y, float z, float scale)
    {
        _x = x;
        _y = y;
        _z = z;
        _scale = scale;
    }

    internal static void Reload() => s_fits.Clear();

    internal static HatFit Find(Entity entity)
    {
        if (entity is SnowMan { } golem && golem.HasPumpkin())
            return s_pumpkin;
        ulong type = entity.GetType();
        if (!s_fits.TryGetValue(type, out HatFit fit))
            s_fits.Add(type, fit = Read(EntityIO.GetKey(entity)));
        return fit;
    }

    internal void MoveOnto(ModelPart head)
    {
        if (head.Cubes.Count == 0)
            return;
        Cube cube = head.Cubes[0];
        GlStateManager.Translatef(_x * Pixel, (cube.Y0 - cube.Y1 + _y) * Pixel, _z * Pixel);
        float scale = Math.Max(cube.X1 - cube.X0, cube.Z1 - cube.Z0) / HeadSize * _scale;
        GlStateManager.Scalef(scale, scale, scale);
    }

    private static HatFit Read(ResourceLocation name)
    {
        var bytes = new List<byte>();
        var file = new JsonValue();
        if (name == null || !JavaResourcePack.JavaAssetRead(name.FileKey(Folder, ".json"), bytes, true) ||
            !Json.JsonParse(Encoding.UTF8.GetString(bytes.ToArray()), file))
            return s_plain;
        JsonValue offset = JavaData.JsonMember(file, "offset");
        return new HatFit(ReadNumber(offset, 0), ReadNumber(offset, 1), ReadNumber(offset, 2),
            (float)JavaData.JsonNumber(file, "scale", 1.0));
    }

    private static float ReadNumber(JsonValue list, int index)
    {
        return list == null ? 0.0f : float.Parse(list.Items[index].Text, CultureInfo.InvariantCulture);
    }
}
