using System.Collections.Generic;
using Arc.Api.Client.Screen;
using Arc.Api.Util;

namespace ArcCreate.Ponder.Menus;

internal static class PonderScreens
{
    private static ClientScreenType s_scene;

    internal static int SceneId => s_scene.SceneId;

    internal static void Register()
    {
        s_scene = ClientScreenType.Register(new Identifier(CreateMod.Id, "ponder"),
            (pad, data, layer) => new PonderScene(pad, layer, (PonderRequest)data));
    }

    internal static bool Open(int pad, string item, int first = 0)
    {
        IReadOnlyList<PonderEntry> entries = PonderBook.Find(item);
        if (entries.Count == 0)
            return false;
        s_scene.Open(pad, new PonderRequest(item, entries, first));
        return true;
    }
}
