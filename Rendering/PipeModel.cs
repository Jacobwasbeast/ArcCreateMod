using System.Collections.Generic;
using Arc.Api.Client.Models;
using ArcCreate.Fluids.Pipes;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Models;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class PipeModel : ContextualBlockModel
{
    private readonly DirectionAxis _across;

    internal PipeModel(JavaBakedModel model, DirectionAxis across) : base(model)
    {
        _across = across;
    }

    protected override void EmitQuads(BlockModelContext context, List<JavaModelQuad> quads)
    {
        quads.AddRange(Quads);
        BlockState state = context.State;
        if (_across != null && _across != FirstPart(state))
            return;
        foreach (Direction side in Direction.Values)
            PipeTrims.Add(quads, PipeTrims.Find(context.View, context.Pos, state, side), side);
        BracketQuads.Add(context.View, context.Pos, quads);
    }

    private static DirectionAxis FirstPart(BlockState state)
    {
        foreach (Direction side in Direction.Values)
            if (side.Axis != DirectionAxis.Y && PipeSearch.IsOpenAt(state, side))
                return DirectionAxis.Y;
        return DirectionAxis.X;
    }
}
