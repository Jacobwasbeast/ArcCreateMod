using Arc;
using ArcCreate.Screens;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Components.Touch;
using ConsolesForever.Platform;

namespace ArcCreate.Hooks;

[Mixin(typeof(TouchControls))]
public static class ToolbeltTouchHooks
{
    [Inject("Draw", At.Return)]
    public static void DrawButton(Minecraft minecraft, long now, ref CallbackInfo ci) => ToolbeltButton.Draw(minecraft);

    [Inject("Begin", At.Head)]
    public static void Press(Minecraft minecraft, TouchFinger finger, TouchPoint touch, MenuRect area,
        ref CallbackInfo ci, ref TouchRole result)
    {
        if (!ToolbeltButton.Press(area, finger.X, finger.Y))
            return;
        result = TouchRole.None;
        ci.Cancel();
    }
}
