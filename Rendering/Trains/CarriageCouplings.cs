using System;
using Arc.Api.Client.Rendering;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Running;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcCreate.Rendering.Trains;

internal static class CarriageCouplings
{
    private const double ViewDistance = 64.0;
    private const double Margin = 3.0 / 16.0;
    private const double HeadLength = 2.0 / 16.0;
    private const double PiecesPerBlock = 4.0;
    private const float QuarterTurn = 90.0f;
    private const float HalfTurn = 180.0f;
    private const double DegreesPerRadian = 180.0 / Math.PI;

    private static readonly Vector3d s_front = new(0.0, 7.0 / 32.0, -1.0);
    private static readonly Vector3d s_back = new(0.0, 7.0 / 32.0, 1.0);

    internal static void Register() => WorldRenderEvents.AfterEntities.Register(Draw);

    private static void Draw(WorldRenderContext context)
    {
        if (Railway.Client.Trains.All.Count == 0)
            return;
        Vector3d camera = GetPlace(context.CameraEntity, context.TickDelta());
        int dimension = Railway.GetDimension(context.World());
        foreach (Train train in Railway.Client.Trains.All)
            for (int i = 0; i < train.Spacings.Length; i++)
                if (train.Carriages[i].FindPresence(dimension)?.Body is { IsShown: true } front &&
                    train.Carriages[i + 1].FindPresence(dimension)?.Body is { IsShown: true } back)
                    Draw(front, back, train.Spacings[i], camera, context.TickDelta());
    }

    private static void Draw(CarriageEntity front, CarriageEntity back, int spacing, Vector3d camera,
        float partialTick)
    {
        Vector3d start = FindEnd(front, front.Carriage.TrailingBogey, front.Carriage.Spacing, s_back, partialTick);
        Vector3d end = FindEnd(back, back.Carriage.LeadingBogey, 0, s_front, partialTick);
        if ((start - camera).LengthSquared > ViewDistance * ViewDistance)
            return;
        Vector3d span = end - start;
        float yaw = (float)(Math.Atan2(span.Z, span.X) * DegreesPerRadian) + QuarterTurn;
        float pitch =
            (float)(Math.Atan2(span.Y, Math.Sqrt(span.X * span.X + span.Z * span.Z)) * DegreesPerRadian);
        Lighting.TurnOn();
        GlStateManager.EnableCull();
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        Minecraft.GetInstance().Textures.BindTexture(Textures.BlocksLocation);
        BlockLight.Use(front.Level, start.ToBlockPos());
        DrawHead(start - camera, -yaw, pitch);
        DrawCable(start - camera, -yaw + HalfTurn, -pitch, span.Length, spacing);
        BlockLight.Use(back.Level, end.ToBlockPos());
        DrawHead(end - camera, -yaw + HalfTurn, -pitch);
    }

    private static void DrawHead(Vector3d place, float yaw, float pitch)
    {
        GlStateManager.PushMatrix();
        Face(place, yaw, pitch);
        BogeyParts.CouplingHead.DrawCentred();
        GlStateManager.PopMatrix();
    }

    private static void DrawCable(Vector3d place, float yaw, float pitch, double length, int spacing)
    {
        int pieces = (int)Math.Round((spacing - 2.0 * Margin - s_back.Z + s_front.Z) * PiecesPerBlock);
        if (pieces <= 0)
            return;
        GlStateManager.PushMatrix();
        Face(place, yaw, pitch);
        GlStateManager.Translatef(0.0f, 0.0f, (float)(Margin + HeadLength));
        GlStateManager.Scalef(1.0f, 1.0f, (float)((length - 2.0 * Margin) * PiecesPerBlock / pieces));
        for (int i = 0; i < pieces; i++)
        {
            BogeyParts.CouplingCable.DrawCentred();
            GlStateManager.Translatef(0.0f, 0.0f, (float)(1.0 / PiecesPerBlock));
        }
        GlStateManager.PopMatrix();
    }

    private static void Face(Vector3d place, float yaw, float pitch)
    {
        GlStateManager.Translatef((float)place.X, (float)place.Y, (float)place.Z);
        GlStateManager.Rotatef(yaw, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(pitch, 1.0f, 0.0f, 0.0f);
    }

    private static Vector3d FindEnd(CarriageEntity body, TrainBogey bogey, int spacing, Vector3d offset,
        float partialTick)
    {
        float turn = body.GetTurn(partialTick);
        float pitch = body.GetPitch(partialTick);
        return offset.Rotate(bogey.GetPitch(partialTick), DirectionAxis.X)
            .Rotate(bogey.GetYaw(partialTick), DirectionAxis.Y).Rotate(-turn - QuarterTurn, DirectionAxis.Y)
            .Rotate(pitch, DirectionAxis.X).Rotate(-HalfTurn, DirectionAxis.Y)
            .Shift(-spacing).Rotate(HalfTurn, DirectionAxis.Y)
            .Rotate(-pitch, DirectionAxis.X).Rotate(turn + QuarterTurn, DirectionAxis.Y) + GetPlace(body, partialTick);
    }

    private static Vector3d Shift(this Vector3d point, double z) => new(point.X, point.Y, point.Z + z);

    private static Vector3d GetPlace(Entity entity, float partialTick)
    {
        return new Vector3d(entity.XOld + (entity.X - entity.XOld) * partialTick,
            entity.YOld + (entity.Y - entity.YOld) * partialTick, entity.ZOld + (entity.Z - entity.ZOld) * partialTick);
    }
}
