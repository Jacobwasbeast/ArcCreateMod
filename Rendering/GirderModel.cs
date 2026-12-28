using System.Collections.Generic;
using Arc.Api.Client.Models;
using ArcCreate.Decoration.Metalwork;
using ConsolesForever.Client.Models;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class GirderModel : ContextualBlockModel
{
    private readonly DirectionAxis _along;

    internal GirderModel(JavaBakedModel model, DirectionAxis along) : base(model)
    {
        _along = along;
    }

    protected override void EmitQuads(BlockModelContext context, List<JavaModelQuad> quads)
    {
        quads.AddRange(Quads);
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
            if ((_along == null || side.Axis == _along) &&
                GirderBlock.IsConnected(context.View, context.Pos, context.State, side))
                quads.AddRange(GirderModels.GetBracket(side).Quads);
    }
}
