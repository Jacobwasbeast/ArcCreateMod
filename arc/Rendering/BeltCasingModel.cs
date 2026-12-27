using System;
using System.Collections.Generic;
using Arc.Api.Client.Models;
using Arc.Api.Util;
using ArcCreate.Belts;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class BeltCasingModel : ContextualBlockModel
{
    private const string Folder = "block/belt_casing/";
    private static readonly string[] s_covers = { "andesite_belt_cover_x", "andesite_belt_cover_z",
        "brass_belt_cover_x", "brass_belt_cover_z" };
    private static readonly JavaBakedModel[] s_coverModels = new JavaBakedModel[s_covers.Length];

    private readonly List<JavaModelQuad> _andesite = new();

    private BeltCasingModel(JavaBakedModel model, TextureAtlasSprite brass, TextureAtlasSprite andesite) : base(model)
    {
        foreach (JavaModelQuad quad in model.Quads)
            _andesite.Add(quad.Sprite == brass ? QuadCopy.Make(quad, andesite) : quad);
    }

    internal static void Load(ModelLoadingContext context)
    {
        Array.Clear(s_coverModels);
        for (int i = 0; i < s_covers.Length; i++)
            context.AddModel(GetCover(i));
        context.ModifyAfterBake((variant, atlas, model) =>
            variant.Id.GetNamespace() == CreateMod.Id && model.Quads.Count != 0 &&
            variant.Id.GetPath().StartsWith(Folder, StringComparison.Ordinal)
                ? new BeltCasingModel(model, atlas.RegisterIcon(CreateMod.Id + ":block/belt/brass_belt_casing"),
                    atlas.RegisterIcon(CreateMod.Id + ":block/belt/andesite_belt_casing"))
                : model);
    }

    protected override void EmitQuads(BlockModelContext context, List<JavaModelQuad> quads)
    {
        BlockState state = context.State;
        bool isBrass = BeltBlock.CasingOf(state) == BeltCasing.Brass;
        quads.AddRange(isBrass ? Quads : _andesite);
        if (!BeltBlock.IsCovered(state))
            return;
        int cover = (isBrass ? 2 : 0) + (HorizontalKineticBlock.FacingOf(state).Axis == DirectionAxis.X ? 0 : 1);
        s_coverModels[cover] ??= ModelLoadingRegistry.GetModel(GetCover(cover));
        quads.AddRange(s_coverModels[cover].Quads);
    }

    private static Identifier GetCover(int index) => new(CreateMod.Id, "block/belt_cover/" + s_covers[index]);
}
