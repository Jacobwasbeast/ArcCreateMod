using System;
using Arc.Api.Client.Particles;
using ConsolesForever.Client.Particles;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Stock;

internal sealed class WavesParticle : Particle
{
    private const int ItemAtlas = 2;
    private const int Frames = 16;
    private const float BlockSize = 5.0f;

    private readonly ISpriteProvider _sprites;
    private readonly float _up;

    internal WavesParticle(Level level, double x, double y, double z, bool isUpright, ISpriteProvider sprites)
        : base(level, x, y + (isUpright ? 1.0 : -1.0), z)
    {
        _sprites = sprites;
        _up = isUpright ? 1.0f : -1.0f;
        Size = BlockSize;
        Lifetime = Frames;
        SetSprite(sprites.GetSprite(0, Frames - 1));
    }

    public override ulong GetType() => ParticleKind.Particle;

    public override int GetParticleTexture() => ItemAtlas;

    public override void Tick()
    {
        if (Age++ >= Lifetime)
            Remove();
        else
            SetSprite(_sprites.GetSprite(Math.Min(Age, Frames - 1), Frames - 1));
    }

    public override void Render(BufferBuilder buffer, Entity camera, float partialTicks, float xa, float ya, float za,
        float xa2, float za2)
    {
        float length = MathF.Sqrt(xa * xa + za * za) * _up;
        base.Render(buffer, camera, partialTicks, xa / length, _up, za / length, 0.0f, 0.0f);
    }
}
