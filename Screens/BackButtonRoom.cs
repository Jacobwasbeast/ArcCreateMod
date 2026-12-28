using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Platform;

namespace ArcCreate.Screens;

internal static class BackButtonRoom
{
    private const float ButtonRight = 40.0f;
    private const float ButtonBottom = 40.0f;

    internal static float ClearX(UINativeContainerScene scene, float x, float y)
    {
        if (!C4JInput.Instance.UsesTouch(scene.PlayerId) ||
            scene.StageY(y) + scene.Top() + scene.ContentShiftY() >= ButtonBottom)
            return x;
        float left = scene.StageX(x) + scene.ContentShiftX() + scene.Frame.Margin();
        return left < ButtonRight ? x + (ButtonRight - left) / UINativeContainerScene.StageScale : x;
    }
}
