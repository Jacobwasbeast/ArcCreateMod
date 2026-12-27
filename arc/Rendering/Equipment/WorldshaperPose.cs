using ConsolesForever.Client.Renderer.State;

namespace ArcCreate.Rendering.Equipment;

internal sealed class WorldshaperPose : IGadgetPose
{
    public void MoveArm(float side)
    {
    }

    public void MoveTool(float side, float recoil)
    {
        GlStateManager.Translatef(side * -0.1f, 0.1f, -0.4f);
        GlStateManager.Rotatef(side * 5.0f, 0.0f, 1.0f, 0.0f);
    }
}
