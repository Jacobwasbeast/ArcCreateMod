using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Contraptions.Stabilizing;
using ArcCreate.Rendering.Carts;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Vehicles;

namespace ArcCreate.Rendering.Contraptions;

internal sealed class StabilizedContraptionRenderer : ContraptionRenderer
{
    internal StabilizedContraptionRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher)
    {
    }

    protected override void Turn(ContraptionEntity entity, float partialTick)
    {
        if (entity is not StabilizedContraptionEntity part)
            return;
        if (part.GetVehicle() is ContraptionEntity parent)
        {
            Vector3d offset = FindPlace(parent, part, partialTick) - GetPosition(part, partialTick);
            GlStateManager.Translatef((float)offset.X, (float)offset.Y, (float)offset.Z);
        }

        GlStateManager.Translatef(0.5f, 0.5f, 0.5f);
        GlStateManager.Rotatef(part.GetTurn(partialTick), 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(-0.5f, -0.5f, -0.5f);
    }

    private static Vector3d FindPlace(ContraptionEntity parent, StabilizedContraptionEntity part, float partialTick)
    {
        Vector3d lag = GetPosition(parent, partialTick) - parent.Position;
        Vector3d place = parent.ToWorld(Vector3d.CentreOf(part.Place), partialTick) - Vector3d.Half + lag;
        return parent.GetVehicle() is Minecart cart
            ? place + CartPose.Of(cart, partialTick).Position - CartPose.GetPosition(cart, partialTick)
            : place;
    }

    private static Vector3d GetPosition(Entity entity, float partialTick)
    {
        return new Vector3d(entity.XOld + (entity.X - entity.XOld) * partialTick,
            entity.YOld + (entity.Y - entity.YOld) * partialTick,
            entity.ZOld + (entity.Z - entity.ZOld) * partialTick);
    }
}
