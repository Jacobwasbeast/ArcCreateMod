using ConsolesForever.Client.Renderer.Vertex;

namespace ArcCreate.Rendering.Outlines;

internal static class OutlineBars
{
    internal static void Add(BufferBuilder builder, float minX, float minY, float minZ, float maxX, float maxY,
        float maxZ, float reach)
    {
        minX -= reach;
        minY -= reach;
        minZ -= reach;
        maxX += reach;
        maxY += reach;
        maxZ += reach;
        AddLevel(builder, minX, minZ, maxX, maxZ, minY);
        AddLevel(builder, minX, minZ, maxX, maxZ, maxY);
        AddWall(builder, minX, minZ, maxX, minZ, minY, maxY);
        AddWall(builder, minX, maxZ, maxX, maxZ, minY, maxY);
        AddWall(builder, minX, minZ, minX, maxZ, minY, maxY);
        AddWall(builder, maxX, minZ, maxX, maxZ, minY, maxY);
    }

    private static void AddLevel(BufferBuilder builder, float minX, float minZ, float maxX, float maxZ, float y)
    {
        builder.Vertex(minX, y, minZ);
        builder.Vertex(maxX, y, minZ);
        builder.Vertex(maxX, y, maxZ);
        builder.Vertex(minX, y, maxZ);
    }

    private static void AddWall(BufferBuilder builder, float fromX, float fromZ, float toX, float toZ, float minY,
        float maxY)
    {
        builder.Vertex(fromX, minY, fromZ);
        builder.Vertex(toX, minY, toZ);
        builder.Vertex(toX, maxY, toZ);
        builder.Vertex(fromX, maxY, fromZ);
    }
}
