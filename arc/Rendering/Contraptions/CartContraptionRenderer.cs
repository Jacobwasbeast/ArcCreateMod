using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Mounted;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities.Vehicles;

namespace ArcCreate.Rendering.Contraptions;

internal sealed class CartContraptionRenderer : ContraptionRenderer
{
    private const double AxleReach = 0.3;

    internal CartContraptionRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher)
    {
    }

    protected override void Turn(ContraptionEntity entity, float partialTick)
    {
        if (entity is not CartContraptionEntity mounted)
            return;
        if (mounted.GetVehicle() is Minecart cart)
            FollowTrack(cart, partialTick);
        GlStateManager.Translatef(0.0f, 0.5f, 0.0f);
        GlStateManager.Rotatef(mounted.GetTurn(partialTick), 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(mounted.GetPitch(partialTick), 0.0f, 0.0f, 1.0f);
        GlStateManager.Rotatef(mounted.InitialYaw, 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(-0.5f, -0.5f, -0.5f);
    }

    private static void FollowTrack(Minecart cart, float partialTick)
    {
        double x = cart.XOld + (cart.X - cart.XOld) * partialTick;
        double y = cart.YOld + (cart.Y - cart.YOld) * partialTick;
        double z = cart.ZOld + (cart.Z - cart.ZOld) * partialTick;
        if (cart.GetPos(x, y, z) is not { } centre)
            return;
        (double trackX, double trackY, double trackZ) = (centre.X, centre.Y, centre.Z);
        double front = cart.GetPosOffs(x, y, z, AxleReach)?.Y ?? trackY;
        double back = cart.GetPosOffs(x, y, z, -AxleReach)?.Y ?? trackY;
        GlStateManager.Translatef((float)(trackX - x), (float)((front + back) / 2.0 - y), (float)(trackZ - z));
    }
}
