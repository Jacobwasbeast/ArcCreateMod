using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Levels;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Drawing;

internal sealed class CrackPainter
{
    private const int DestinationColour = 8;
    private const int SourceColour = 2;
    private const float Nearer = -3.0f;

    private readonly SceneWorld _world;
    private readonly BlockRenderer _renderer;

    internal CrackPainter(SceneWorld world)
    {
        _world = world;
        _renderer = new BlockRenderer(world.Stage);
    }

    internal void Draw(Selection shown)
    {
        if (_world.Cracks.Count == 0)
            return;
        Minecraft minecraft = Minecraft.GetInstance();
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        minecraft.Textures.BindTexture(Textures.BlocksLocation);
        GlStateManager.DisableLighting();
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(DestinationColour, SourceColour);
        GlStateManager.PolygonOffset(Nearer, Nearer);
        GlStateManager.EnablePolygonOffset();
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        builder.Begin();
        builder.NoColor();
        foreach ((BlockPos pos, int crack) in _world.Cracks)
            if (shown.Contains(pos))
                _renderer.TesselateInWorldFixedTexture(_world.GetBlock(pos), pos,
                    minecraft.LevelRenderer.DestroyStages[crack]);
        builder.End();
        GlStateManager.PolygonOffset(0.0f, 0.0f);
        GlStateManager.DisablePolygonOffset();
        GlStateManager.DisableBlend();
        GlStateManager.EnableLighting();
    }
}
