using Arc;
using ArcCreate.Ponder.Menus;
using ArcCreate.Screens;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Components.Touch;
using ConsolesForever.Platform;

namespace ArcCreate.Hooks;

[Mixin(typeof(TouchControls))]
public static class HudButtonHooks
{
    [Inject("Draw", At.Return)]
    public static void DrawButtons(Minecraft minecraft, long now, ref CallbackInfo ci)
    {
        ToolbeltButton.Draw(minecraft);
        PonderButton.Draw(minecraft);
    }

    [Inject("Begin", At.Head)]
    public static void Press(Minecraft minecraft, TouchFinger finger, TouchPoint touch, MenuRect area,
        ref CallbackInfo ci, ref TouchRole result)
    {
        if (!ToolbeltButton.Press(area, finger.X, finger.Y) && !PonderButton.Press(area, finger.X, finger.Y))
            return;
        result = TouchRole.None;
        ci.Cancel();
    }
}
