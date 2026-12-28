using System.Collections.Generic;
using Arc.Api.Client.Models;
using ConsolesForever.Client.Models;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class PipeOpeningModel : ContextualBlockModel
{
    private readonly Direction _side;

    internal PipeOpeningModel(JavaBakedModel model, Direction side) : base(model)
    {
        _side = side;
    }

    protected override void EmitQuads(BlockModelContext context, List<JavaModelQuad> quads)
    {
        quads.AddRange(Quads);
        PipeTrims.Add(quads, PipeTrims.Find(context.View, context.Pos, context.State, _side), _side);
    }
}
