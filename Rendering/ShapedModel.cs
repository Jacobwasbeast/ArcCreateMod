using System.Collections.Generic;
using Arc.Api.Client.Models;
using ArcCreate.Brackets;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class ShapedModel : JavaBakedModel
{
    private static readonly List<JavaModelQuad> s_nothing = new();

    private ShapedModel(JavaBakedModel original)
    {
        Quads = original.Quads;
        Particle = original.Particle;
        Sprite = original.Sprite;
        AmbientOcclusion = original.AmbientOcclusion;
        Display = original.Display;
    }

    internal static void Load(ModelLoadingContext context)
    {
        context.ModifyAfterBake((variant, atlas, model) =>
            variant.Id.GetNamespace() == CreateMod.Id && model.GetType() == typeof(JavaBakedModel)
                ? new ShapedModel(model)
                : model);
    }

    public override List<JavaModelQuad> GetBlockQuads(BlockRenderer renderer, BlockState state, BlockPos pos)
    {
        List<JavaModelQuad> quads =
            state.GetBlock().GetRenderShape(state) == BlockRenderShape.Invisible ? s_nothing : Quads;
        if (state.GetBlock() is not IBracketable)
            return quads;
        var braced = new List<JavaModelQuad>(quads);
        BracketQuads.Add(renderer.LevelSource, pos, braced);
        return braced;
    }
}
