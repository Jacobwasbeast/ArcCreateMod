using System.Collections.Generic;
using Arc.Api.Client.Models;
using ArcCreate.Generators.Wheels;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class WheelPart : SpinningPart
{
    private static readonly Dictionary<TextureAtlasSprite, TextureAtlasSprite[]> s_sprites = new();
    private readonly WheelWood _wood;

    private WheelPart(string model, WheelWood wood) : base(model, Direction.UP)
    {
        _wood = wood;
    }

    internal static WheelPart[] Small { get; } = Make("block/water_wheel/wheel");
    internal static WheelPart[] Large { get; } = Make("block/large_water_wheel/block");
    internal static WheelPart[] Extension { get; } = Make("block/large_water_wheel/block_extension");

    private static WheelPart[] Make(string model)
    {
        return System.Array.ConvertAll(WheelWood.All, wood => new WheelPart(model, wood));
    }

    internal static void Load(ModelLoadingContext context)
    {
        Small[0].Request(context);
        Large[0].Request(context);
        Extension[0].Request(context);
        s_sprites.Clear();
        context.ModifyAfterBake((variant, atlas, model) =>
        {
            if (s_sprites.Count == 0)
                AddSprites(atlas);
            return model;
        });
    }

    private static void AddSprites(IIconRegister atlas)
    {
        var planks = new TextureAtlasSprite[WheelWood.All.Length];
        var logs = new TextureAtlasSprite[planks.Length];
        var tops = new TextureAtlasSprite[planks.Length];
        foreach (WheelWood wood in WheelWood.All)
        {
            planks[wood.Index] = atlas.RegisterIcon(wood.PlanksTexture);
            logs[wood.Index] = atlas.RegisterIcon(wood.LogTexture);
            tops[wood.Index] = atlas.RegisterIcon(wood.LogTopTexture);
        }

        s_sprites[planks[WheelWood.Oak.Index]] = planks;
        s_sprites[logs[WheelWood.Oak.Index]] = logs;
        s_sprites[tops[WheelWood.Oak.Index]] = tops;
    }

    protected override TextureAtlasSprite GetSprite(JavaModelQuad quad)
    {
        return s_sprites.TryGetValue(quad.Sprite, out TextureAtlasSprite[] sprites)
            ? sprites[_wood.Index]
            : quad.Sprite;
    }
}
