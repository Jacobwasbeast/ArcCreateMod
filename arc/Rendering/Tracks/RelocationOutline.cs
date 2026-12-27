using System.Collections.Generic;
using Arc.Api.Client.Rendering;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Relocation;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Tracks;

internal static class RelocationOutline
{
    private const int FreeColor = 0x95CD41;
    private const int BlockedColor = 0xEA5C2B;
    private const int Solid = 255;
    private const double Drop = 0.925;
    private const float BogeyWidth = 1.0f / 4.0f;
    private const float CouplingWidth = 1.0f / 6.0f;

    internal static void Register() => WorldRenderEvents.AfterEntities.Register(Draw);

    private static void Draw(WorldRenderContext context)
    {
        if (context.CameraEntity is not LocalPlayer { UserIndex: >= 0 } player ||
            RelocationPick.Of(player).Spot is not { } spot)
            return;
        int free = spot.IsFree ? spot.Places.Count : spot.Places.Count - 1;
        if (free > 1)
            Draw(context, spot.Places, 1, free, FreeColor);
        if (!spot.IsFree && free > 0)
            Draw(context, spot.Places, free, spot.Places.Count, BlockedColor);
    }

    private static void Draw(WorldRenderContext context, IReadOnlyList<Vector3d> places, int first, int end, int color)
    {
        BufferBuilder buffer = Beams.Begin(context, color, Solid);
        for (int i = first; i < end; i++)
            Beams.Add(buffer, Lower(places[i - 1]), Lower(places[i]), i % 2 == 1 ? BogeyWidth : CouplingWidth);
        Beams.End();
    }

    private static Vec3 Lower(Vector3d place) => Vec3.NewTemp(place.X, place.Y - Drop, place.Z);
}
