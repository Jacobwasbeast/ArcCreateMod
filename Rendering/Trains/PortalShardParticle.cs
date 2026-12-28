using System;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Blocks;
using ConsolesForever.Client.Particles.Terrain;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Trains;

internal sealed class PortalShardParticle : TerrainParticle
{
    private const int FullBright = 0xF000F0;
    private const float BaseSize = 0.525f;
    private const float SizeSpread = 0.25f;
    private const int ShortestLife = 1;
    private const int LifeSpread = 12;

    private static readonly (int X, int Y, int Z)[] s_corners =
    {
        (1, 1, -1), (1, 1, 1), (-1, 1, 1), (-1, 1, -1), (-1, -1, -1), (-1, -1, 1), (1, -1, 1), (1, -1, -1),
        (-1, -1, 1), (-1, 1, 1), (1, 1, 1), (1, -1, 1), (1, -1, -1), (1, 1, -1), (-1, 1, -1), (-1, -1, -1),
        (-1, -1, -1), (-1, 1, -1), (-1, 1, 1), (-1, -1, 1), (1, -1, 1), (1, 1, 1), (1, 1, -1), (1, -1, -1)
    };

    private readonly float _size;

    internal PortalShardParticle(Level level, Vector3d place, Vector3d motion) : base(level, place.X, place.Y, place.Z,
        motion.X, motion.Y, motion.Z, Blocks.QuartzBlock.DefaultBlockState)
    {
        _size = BaseSize + Random.NextFloat() * SizeSpread;
        Lifetime = ShortestLife + Random.NextInt(LifeSpread);
        Gravity = 0.0f;
        HasPhysics = false;
        Red = 0.25f;
        Green = 0.0f;
        Blue = 0.5f;
        Xd = motion.X;
        Yd = motion.Y;
        Zd = motion.Z;
        Init();
    }

    public override int GetLightColor(float partialTicks) => FullBright;

    public override void Render(BufferBuilder buffer, Entity camera, float partialTicks, float xa, float ya, float za,
        float xa2, float za2)
    {
        float age = Math.Clamp((Age + partialTicks) / Lifetime, 0.0f, 1.0f);
        float size = _size * (1.0f - age * age * age);
        float x = (float)(Xo + (X - Xo) * partialTicks - XOff);
        float y = (float)(Yo + (Y - Yo) * partialTicks - YOff);
        float z = (float)(Zo + (Z - Zo) * partialTicks - ZOff);
        float u = (Sprite.GetU0(false) + Sprite.GetU1(false)) / 2.0f;
        float v = (Sprite.GetV0(false) + Sprite.GetV1(false)) / 2.0f;
        buffer.SetColor(Red, Green, Blue, 1.0f);
        buffer.Tex2(FullBright);
        foreach ((int cornerX, int cornerY, int cornerZ) in s_corners)
            buffer.VertexUV(x + cornerX * size, y + cornerY * size, z + cornerZ * size, u, v);
    }
}
