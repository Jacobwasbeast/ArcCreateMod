using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Rendering.Carts;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities.Vehicles;

namespace ArcCreate.Rendering.Contraptions;

internal sealed class CartContraptionRenderer : OrientedContraptionRenderer
{
    internal CartContraptionRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher)
    {
    }

    protected override void Turn(ContraptionEntity entity, float partialTick)
    {
        if (entity.GetVehicle() is Minecart cart)
        {
            Vector3d offset = CartPose.Of(cart, partialTick).Position - CartPose.GetPosition(cart, partialTick);
            GlStateManager.Translatef((float)offset.X, (float)offset.Y, (float)offset.Z);
        }

        base.Turn(entity, partialTick);
    }
}
