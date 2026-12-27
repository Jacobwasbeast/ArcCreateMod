using System;
using System.Collections.Generic;
using Arc.Api.Client.Models;
using ConsolesForever.Client.Models;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Connected;

internal sealed class JoinedModel : ContextualBlockModel
{
    private readonly JoinedQuad[][] _joined;

    internal JoinedModel(JavaBakedModel model, JoinedQuad[][] joined) : base(model)
    {
        _joined = joined;
    }

    protected override void EmitQuads(BlockModelContext context, List<JavaModelQuad> quads)
    {
        TextureJoining joining = JoinedTextures.Find(context.State.GetBlock());
        if (joining == null)
        {
            quads.AddRange(Quads);
            return;
        }

        int look = joining.Looks == 1 ? 0 : (int)((uint)context.WorldPos.GetHashCode() % (uint)joining.Looks);
        ReadOnlySpan<JoinedSheet> sheets = joining.GetSheets(look);
        for (int i = 0; i < Quads.Count; i++)
            quads.Add(_joined[i] == null ? Quads[i] : Pick(context, joining, sheets, Quads[i], _joined[i]));
    }

    private static JavaModelQuad Pick(BlockModelContext context, TextureJoining joining,
        ReadOnlySpan<JoinedSheet> sheets, JavaModelQuad plain, JoinedQuad[] choices)
    {
        Direction face = Direction.From3DDataValue(plain.Face);
        foreach (JoinedQuad choice in choices)
        {
            if (sheets.IndexOf(choice.Sheet) < 0 || !joining.Covers(choice.Sheet, context.State, face))
                continue;
            if (plain.CullFace >= 0 && !context.State.GetBlock().ShouldRenderFace(context.State, context.View,
                    context.Pos, Direction.From3DDataValue(plain.CullFace)))
                return plain;
            return choice.Get(joining.Find(context, face, choice.Sheet.Layout.HasCorners));
        }

        return plain;
    }
}
