using System.Collections.Generic;
using Arc.Api.Client.Rendering;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Models;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering;

internal static class BracketQuads
{
    internal static void Add(LevelSource view, BlockPos pos, List<JavaModelQuad> quads)
    {
        if (BlockEntityRenderData.Get(view, pos) is not BlockState bracket)
            return;
        var parts = new List<JavaBakedModel>();
        JavaBlockModels.Get(bracket, pos.X, pos.Y, pos.Z, parts);
        foreach (JavaBakedModel part in parts)
            quads.AddRange(part.Quads);
    }
}
