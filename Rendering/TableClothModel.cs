using System.Collections.Generic;
using Arc.Api.Client.Models;
using ConsolesForever.Blocks;
using ConsolesForever.Client.Models;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class TableClothModel : ContextualBlockModel
{
    private const int Sides = 4;

    private readonly JavaModelQuad[][] _corners = new JavaModelQuad[Sides][];

    internal TableClothModel(JavaBakedModel model) : base(model)
    {
        foreach (JavaModelQuad quad in model.Quads)
            quad.AmbientOcclusion = false;
    }

    protected override void EmitQuads(BlockModelContext context, List<JavaModelQuad> quads)
    {
        quads.AddRange(Quads);
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
            if (IsOpen(context, side) && IsOpen(context, side.GetClockWise()))
                quads.AddRange(_corners[side.Data2D] ??= MakeCorner(side));
    }

    private static bool IsOpen(BlockModelContext context, Direction side)
    {
        Block cloth = context.State.GetBlock();
        return cloth.ShouldRenderFace(context.State, context.View, context.Pos, side);
    }

    private JavaModelQuad[] MakeCorner(Direction side)
    {
        IReadOnlyList<JavaModelQuad> quads = TableClothModels.GetCornerModel(side).Quads;
        var corner = new JavaModelQuad[quads.Count];
        for (int i = 0; i < corner.Length; i++)
        {
            corner[i] = QuadCopy.Make(quads[i], Quads[0].Sprite);
            corner[i].AmbientOcclusion = false;
        }

        return corner;
    }
}
