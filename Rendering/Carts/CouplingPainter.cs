using System.Collections.Generic;
using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Networking;
using Arc.Api.Client.Rendering;
using ArcCreate.Carts;
using ArcCreate.Carts.Couplings;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Vehicles;

namespace ArcCreate.Rendering.Carts;

internal static class CouplingPainter
{
    private static readonly List<Minecart> s_carts = new();

    internal static void Register()
    {
        ClientEntityEvents.EntityLoad.Register((entity, level) =>
        {
            if (entity is Minecart cart && !s_carts.Contains(cart))
                s_carts.Add(cart);
        });
        ClientEntityEvents.EntityUnload.Register((entity, level) =>
        {
            if (entity is Minecart cart)
                s_carts.Remove(cart);
        });
        ClientPlayConnectionEvents.Disconnect.Register((handler, client) => s_carts.Clear());
        WorldRenderEvents.AfterEntities.Register(Draw);
    }

    internal static bool IsCoupled(Minecart cart)
    {
        if (CartPartner.Find(cart) != null)
            return true;
        foreach (Minecart other in s_carts)
            if (other.Level == cart.Level && CartPartner.Find(other) == cart)
                return true;
        return false;
    }

    private static void Draw(WorldRenderContext context)
    {
        foreach (Minecart cart in s_carts)
            if (cart.Level == context.World() && CartPartner.Find(cart) is { } partner)
                Draw(context, cart, partner);
    }

    private static void Draw(WorldRenderContext context, Minecart cart, Minecart partner)
    {
        float partialTicks = context.TickDelta();
        Entity viewer = context.CameraEntity;
        var camera = new Vector3d(viewer.XOld + (viewer.X - viewer.XOld) * partialTicks,
            viewer.YOld + (viewer.Y - viewer.YOld) * partialTicks,
            viewer.ZOld + (viewer.Z - viewer.ZOld) * partialTicks);
        Vector3d middle = (CartHeading.PositionOf(cart) + CartHeading.PositionOf(partner)) * 0.5;
        var end = new CouplingEnd(cart, middle, partialTicks);
        var partnerEnd = new CouplingEnd(partner, middle, partialTicks);
        Vector3d span = partnerEnd.Point - end.Point;
        float yaw = (float)-CartHeading.GetAngle(span);
        Lighting.TurnOn();
        GlStateManager.EnableCull();
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        Minecraft.GetInstance().Textures.BindTexture(Textures.BlocksLocation);
        BlockLight.Use(cart.Level, CartHeading.PositionOf(cart).ToBlockPos());
        end.Draw(camera, yaw);
        BlockLight.Use(cart.Level, CartHeading.PositionOf(partner).ToBlockPos());
        partnerEnd.Draw(camera, yaw);
        BlockLight.Use(cart.Level, middle.ToBlockPos());
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)(end.Point.X - camera.X), (float)(end.Point.Y - camera.Y),
            (float)(end.Point.Z - camera.Z));
        GlStateManager.Rotatef(yaw, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef((float)CartHeading.GetClimb(span), 0.0f, 0.0f, 1.0f);
        GlStateManager.Scalef((float)span.Length, 1.0f, 1.0f);
        CouplingParts.Connector.DrawCentred();
        GlStateManager.PopMatrix();
    }
}
