using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Contraptions.Mounted;
using ArcCreate.Rendering.Carts;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities.Vehicles;

namespace ArcCreate.Rendering.Contraptions;

internal sealed class CartContraptionRenderer : ContraptionRenderer
{
    internal CartContraptionRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher)
    {
    }

    protected override void Turn(ContraptionEntity entity, float partialTick)
    {
        if (entity is not CartContraptionEntity mounted)
            return;
        if (mounted.GetVehicle() is Minecart cart)
        {
            Vector3d offset = CartPose.Of(cart, partialTick).Position - CartPose.GetPosition(cart, partialTick);
            GlStateManager.Translatef((float)offset.X, (float)offset.Y, (float)offset.Z);
        }

        GlStateManager.Translatef(0.0f, 0.5f, 0.0f);
        GlStateManager.Rotatef(mounted.GetTurn(partialTick), 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(mounted.GetPitch(partialTick), 0.0f, 0.0f, 1.0f);
        GlStateManager.Rotatef(mounted.InitialYaw, 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(-0.5f, -0.5f, -0.5f);
    }
}
