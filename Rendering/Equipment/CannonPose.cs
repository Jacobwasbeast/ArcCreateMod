using ConsolesForever.Client.Renderer.State;

namespace ArcCreate.Rendering.Equipment;

internal sealed class CannonPose : IGadgetPose
{
    private const float Size = 0.75f;
    private const float RecoilAngle = 80.0f;

    public void MoveArm(float side)
    {
        GlStateManager.Translatef(side * -0.09f, -0.275f, -0.25f);
        GlStateManager.Rotatef(side * -10.0f, 0.0f, 0.0f, 1.0f);
    }

    public void MoveTool(float side, float recoil)
    {
        GlStateManager.Translatef(side * -0.1f, 0.0f, 0.14f);
        GlStateManager.Scalef(Size, Size, Size);
        GlStateManager.Rotatef(recoil * RecoilAngle, 1.0f, 0.0f, 0.0f);
    }
}
