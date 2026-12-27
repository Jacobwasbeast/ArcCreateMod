namespace ArcCreate.Rendering.Equipment;

internal interface IGadgetPose
{
    void MoveArm(float side);

    void MoveTool(float side, float recoil);
}
