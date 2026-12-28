using System.Collections.Generic;
using Arc.Api.Client.Models;
using ConsolesForever.Blocks;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Textures;

namespace ArcCreate.Rendering.Connected;

internal static class JoinedTextures
{
    private static readonly Dictionary<Block, TextureJoining> s_joinings = new();
    private static readonly Dictionary<string, List<JoinedSheet>> s_sheets = new();

    internal static void Register(TextureJoining joining, params Block[] blocks)
    {
        foreach (Block block in blocks)
            s_joinings.Add(block, joining);
        for (int look = 0; look < joining.Looks; look++)
        {
            foreach (JoinedSheet sheet in joining.GetSheets(look))
                AddSheet(sheet);
        }
    }

    internal static TextureJoining Find(Block block)
    {
        return s_joinings.TryGetValue(block, out TextureJoining joining) ? joining : null;
    }

    internal static void Load(ModelLoadingContext context)
    {
        context.ModifyAfterBake((variant, atlas, model) => Join(atlas, model));
    }

    private static void AddSheet(JoinedSheet sheet)
    {
        if (!s_sheets.TryGetValue(sheet.Plain, out List<JoinedSheet> sheets))
            s_sheets.Add(sheet.Plain, sheets = new List<JoinedSheet>());
        if (!sheets.Contains(sheet))
            sheets.Add(sheet);
    }

    private static JavaBakedModel Join(IIconRegister atlas, JavaBakedModel model)
    {
        JoinedQuad[][] joined = null;
        for (int i = 0; i < model.Quads.Count; i++)
        {
            JavaModelQuad quad = model.Quads[i];
            if (!s_sheets.TryGetValue(quad.Sprite.Name, out List<JoinedSheet> sheets))
                continue;
            joined ??= new JoinedQuad[model.Quads.Count][];
            joined[i] = new JoinedQuad[sheets.Count];
            for (int choice = 0; choice < sheets.Count; choice++)
                joined[i][choice] = new JoinedQuad(quad, sheets[choice], atlas.RegisterIcon(sheets[choice].Joined));
        }

        return joined == null ? model : new JoinedModel(model, joined);
    }
}
