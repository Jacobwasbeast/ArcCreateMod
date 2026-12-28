using ConsolesForever.Client.Gui;
using ConsolesForever.Client.Renderer.State;

namespace ArcCreate.Rendering;

internal static class OutlinedText
{
    private const int OutlineColour = unchecked((int)0xFF333333);
    private const float Lift = 0.5f;

    internal static void Draw(Font font, string text, int x, int y, int colour)
    {
        for (int across = -1; across <= 1; across++)
        for (int down = -1; down <= 1; down++)
            if (across != 0 || down != 0)
                font.Draw(text, x + across, y + down, OutlineColour);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(0.0f, 0.0f, Lift);
        font.Draw(text, x, y, colour);
        GlStateManager.PopMatrix();
    }
}
