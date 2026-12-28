using ArcCreate.Packages.Packagers;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Rendering.Packages;

internal sealed class PackagerRenderer : BlockEntityRenderer
{
    private const float HatchReach = 0.49999f;
    private const float BoxLift = 1.0f / 8.0f;
    private const float BoxScale = 1.49f;
    private const float VerticalYaw = 270.0f;

    private readonly SpinningPart _tray;

    internal PackagerRenderer(SpinningPart tray)
    {
        _tray = tray;
    }

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        if (breakProgress >= 0)
            return;
        var packager = (PackagerBlockEntity)blockEntity;
        Direction inward = packager.Facing.GetOpposite();
        BindTexture(Textures.BlocksLocation);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x + 0.5f, (float)y + 0.5f, (float)z + 0.5f);
        DrawHatch(packager.IsHatchOpen ? PackageParts.OpenHatch : PackageParts.ClosedHatch, inward);
        float offset = packager.GetTrayOffset(a);
        GlStateManager.Translatef(inward.StepX * offset, inward.StepY * offset, inward.StepZ * offset);
        GlStateManager.Rotatef(inward.Axis == DirectionAxis.Y ? VerticalYaw : inward.ToYRot(), 0.0f, 1.0f, 0.0f);
        _tray.DrawHere(Direction.North);
        DrawBox(packager.ShownBox);
        GlStateManager.PopMatrix();
    }

    private static void DrawHatch(SpinningPart hatch, Direction inward)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(inward.StepX * HatchReach, inward.StepY * HatchReach, inward.StepZ * HatchReach);
        hatch.DrawHere(inward);
        GlStateManager.PopMatrix();
    }

    private static void DrawBox(ItemInstance box)
    {
        if (box.IsEmpty())
            return;
        GlStateManager.Translatef(0.0f, BoxLift, 0.0f);
        GlStateManager.Scalef(BoxScale, BoxScale, BoxScale);
        Minecraft.GetInstance().ItemRenderer.RenderStatic(box, null, TransformType.Fixed, 1.0f, false, null);
    }
}
