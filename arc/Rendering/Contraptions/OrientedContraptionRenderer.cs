using ArcCreate.Contraptions;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;

namespace ArcCreate.Rendering.Contraptions;

internal class OrientedContraptionRenderer : ContraptionRenderer
{
    internal OrientedContraptionRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher)
    {
    }

    protected override void Turn(ContraptionEntity entity, float partialTick)
    {
        var oriented = (OrientedContraptionEntity)entity;
        GlStateManager.Translatef(0.0f, 0.5f, 0.0f);
        GlStateManager.Rotatef(oriented.GetTurn(partialTick), 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(oriented.GetPitch(partialTick), 0.0f, 0.0f, 1.0f);
        GlStateManager.Rotatef(oriented.InitialYaw, 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(-0.5f, -0.5f, -0.5f);
    }
}
