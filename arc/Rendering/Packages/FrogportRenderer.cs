using ArcCreate.Packages;
using ArcCreate.Packages.Ports;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Packages;

internal sealed class FrogportRenderer : BlockEntityRenderer
{
    private const float PivotY = 2.0f / 16.0f;
    private const float PivotZ = 3.0f / 16.0f;
    private const float ModelTongue = 7.0f / 16.0f;
    private const float BoxLift = 3.0f / 16.0f;
    private const float SmallestBox = 0.45f;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        if (breakProgress >= 0)
            return;
        var port = (FrogportBlockEntity)blockEntity;
        var pose = new FrogPose(port, a);
        BindTexture(Textures.BlocksLocation);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x + 0.5f, (float)y + 0.5f, (float)z + 0.5f);
        if (port.Tongue.Box.GetItem() is PackageItem item && pose.BoxScale >= SmallestBox)
            DrawBox(item, pose, port.Tongue.IsSending);
        GlStateManager.Rotatef(port.Yaw, 0.0f, 1.0f, 0.0f);
        PortParts.Body.DrawHere(Direction.North);
        DrawTilted(PortParts.Head, pose.HeadPitch, 1.0f);
        DrawTilted(PortParts.Tongue, pose.TonguePitch, pose.TongueLength / ModelTongue);
        GlStateManager.PopMatrix();
        base.Render(blockEntity, x, y, z, a, breakProgress, translucent, alpha, useDisplayList);
    }

    private static void DrawTilted(SpinningPart part, float pitch, float length)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(0.0f, PivotY, PivotZ);
        GlStateManager.Rotatef(pitch, 1.0f, 0.0f, 0.0f);
        GlStateManager.Scalef(1.0f, 1.0f, length);
        GlStateManager.Translatef(0.0f, -PivotY, -PivotZ);
        part.DrawHere(Direction.North);
        GlStateManager.PopMatrix();
    }

    private static void DrawBox(PackageItem item, in FrogPose pose, bool isHung)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)pose.BoxPlace.X, (float)pose.BoxPlace.Y + BoxLift, (float)pose.BoxPlace.Z);
        GlStateManager.Scalef(pose.BoxScale, pose.BoxScale, pose.BoxScale);
        PackageParts.FindBox(item)?.DrawHere(Direction.North);
        if (isHung)
            PackageParts.FindRigging(item)?.DrawHere(Direction.North);
        GlStateManager.PopMatrix();
    }
}
