using System;
using System.Collections.Generic;
using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using ConsolesForever.Client.Models;

namespace ArcCreate.Rendering;

internal sealed class TunnelModel : ContextualBlockModel
{
    private const string Folder = "block/tunnel/brass_tunnel/";
    private const string Top = "tunnel/brass_tunnel_top";
    private const int Grid = 2;
    private const int Tiles = Grid * Grid;

    private readonly List<JavaModelQuad>[] _joined = new List<JavaModelQuad>[Tiles];

    private TunnelModel(JavaBakedModel model, JoinedSprite top) : base(model)
    {
        for (int tile = 0; tile < Tiles; tile++)
        {
            _joined[tile] = new List<JavaModelQuad>(model.Quads.Count);
            foreach (JavaModelQuad quad in model.Quads)
                _joined[tile].Add(top.Covers(quad) ? top.Apply(quad, tile) : quad);
        }
    }

    internal static void Load(ModelLoadingContext context)
    {
        context.ModifyAfterBake((variant, atlas, model) =>
            variant.Id.GetNamespace() == CreateMod.Id && model.Quads.Count != 0 &&
            variant.Id.GetPath().StartsWith(Folder, StringComparison.Ordinal)
                ? new TunnelModel(model, new JoinedSprite(atlas, Top, Grid))
                : model);
    }

    protected override void EmitQuads(BlockModelContext context, List<JavaModelQuad> quads)
    {
        quads.AddRange(BlockEntityRenderData.Get(context.View, context.Pos) is int tile ? _joined[tile] : Quads);
    }
}
