using System;
using System.Collections.Generic;
using Arc.Api.Client.Models;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Models;

namespace ArcCreate.Rendering;

internal sealed class HideableModel : ContextualBlockModel
{
    private readonly Predicate<BlockState> _isShown;

    internal HideableModel(JavaBakedModel model, Predicate<BlockState> isShown) : base(model)
    {
        _isShown = isShown;
    }

    protected override void EmitQuads(BlockModelContext context, List<JavaModelQuad> quads)
    {
        if (_isShown(context.State))
            quads.AddRange(Quads);
    }
}
