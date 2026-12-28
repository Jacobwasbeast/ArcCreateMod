using ArcCreate.Packages;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Entities;
using ConsolesForever.Util.Math;

namespace ArcCreate.Rendering.Packages;

internal sealed class PackageRenderer : EntityRenderer
{
    private const float Shadow = 0.5f;
    private const float QuarterTurn = 90.0f;

    internal PackageRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher)
    {
        ShadowRadius = Shadow;
    }

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        if (entity is not PackageEntity package || package.Box.GetItem() is not PackageItem item ||
            PackageParts.FindBox(item) is not { } box)
            return;
        float turn = package.YRotO + Mth.WrapDegrees(package.YRot - package.YRotO) * partialTick;
        BindTexture(Textures.BlocksLocation);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        GlStateManager.Rotatef(-(turn + QuarterTurn), 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(-0.5f, 0.0f, -0.5f);
        box.DrawCentred();
        GlStateManager.PopMatrix();
    }
}
