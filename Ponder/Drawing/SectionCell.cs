using System;
using ConsolesForever.Client.Renderer.State;

namespace ArcCreate.Ponder.Drawing;

internal readonly record struct SectionCell(int Solid, int Translucent) : IDisposable
{
    internal const int Nothing = -1;

    public void Dispose()
    {
        Delete(Solid);
        Delete(Translucent);
    }

    internal void Draw(bool isTranslucent)
    {
        int list = isTranslucent ? Translucent : Solid;
        if (list != Nothing)
            GlStateManager.CallList(list);
    }

    private static void Delete(int list)
    {
        if (list != Nothing)
            GlStateManager.DeleteLists(list, 1);
    }
}
