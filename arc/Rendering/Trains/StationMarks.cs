using System;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Stations;
using ConsolesForever.Client.Gui;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Levels.Storage;

namespace ArcCreate.Rendering.Trains;

internal static class StationMarks
{
    private const string MapPrefix = "map_";
    private const float Middle = 64.0f;
    private const float IconSize = 4.0f;
    private const float IconDepth = -0.05f;
    private const float NameDepth = -0.055f;
    private const float NameDrop = 4.0f;
    private const float NameWidth = 25.0f;
    private const float LargestName = 2.0f / 3.0f;
    private const int White = unchecked((int)0xFFFFFFFF);

    private static readonly StandaloneTexture s_icon = new("map/decorations/station");

    internal static void Draw(MapInstance map)
    {
        MapItemSavedData data = map.Data;
        if (!int.TryParse(data.Id.AsSpan(MapPrefix.Length), out int id))
            return;
        foreach (TrackGraph graph in Railway.Client.Graphs)
            foreach (EdgePoint point in graph.Points)
                if (point is StationPoint station && station.Maps.Contains(id) &&
                    StationMaps.FindMark(data, station, Railway.Client) is { } mark)
                    Draw(map.Renderer.Font, station.Name, (float)mark.X + Middle, (float)mark.Z + Middle);
    }

    private static void Draw(Font font, string name, float x, float y)
    {
        s_icon.Bind();
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        Tesselator tesselator = Tesselator.GetInstance();
        BufferBuilder builder = tesselator.Builder;
        builder.Begin();
        builder.VertexUV(x - IconSize, y + IconSize, IconDepth, 0.0f, 1.0f);
        builder.VertexUV(x + IconSize, y + IconSize, IconDepth, 1.0f, 1.0f);
        builder.VertexUV(x + IconSize, y - IconSize, IconDepth, 1.0f, 0.0f);
        builder.VertexUV(x - IconSize, y - IconSize, IconDepth, 0.0f, 0.0f);
        tesselator.End();
        int width = font.Width(name);
        if (width == 0)
            return;
        float size = Math.Min(NameWidth / width, LargestName);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x - width * size / 2.0f, y + NameDrop, NameDepth);
        GlStateManager.Scalef(size, size, 1.0f);
        font.Draw(name, 0, 0, White);
        GlStateManager.PopMatrix();
    }
}
