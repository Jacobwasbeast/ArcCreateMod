using Arc.Api.Client.Particles;
using ArcCreate.Decoration.Bells;
using ConsolesForever.Client.Particles;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Souls;

internal sealed class SoulBaseParticle : Particle
{
    private const int ItemAtlas = 2;
    private const int Frames = 8;
    private const int LoopLength = 16;
    private const float LongestLife = 90.0f;
    private const float LifeSpread = 0.36f;
    private const float LifeShare = 0.64f;
    private const double Raise = 0.01;

    private readonly ISpriteProvider _sprites;

    internal SoulBaseParticle(Level level, double x, double y, double z, ISpriteProvider sprites)
        : base(level, x, y + Raise, z)
    {
        _sprites = sprites;
        Size = SoulParticle.BlockSize;
        Lifetime = (int)(LongestLife / (Random.NextFloat() * LifeSpread + LifeShare));
        SetSprite(sprites.GetSprite(0, Frames - 1));
    }

    public override ulong GetType() => ParticleKind.Particle;

    public override int GetParticleTexture() => ItemAtlas;

    public override int GetLightColor(float partialTicks) => SoulParticle.FullBright;

    public override void Tick()
    {
        if (Age++ >= Lifetime || !SoulPulses.IsDark(Level, new BlockPos(X, Y, Z)))
        {
            Remove();
            return;
        }

        SetSprite(_sprites.GetSprite(Age % LoopLength * Frames / LoopLength, Frames - 1));
    }

    public override void Render(BufferBuilder buffer, Entity camera, float partialTicks, float xa, float ya, float za,
        float xa2, float za2)
    {
        base.Render(buffer, camera, partialTicks, 1.0f, 0.0f, 0.0f, 0.0f, 1.0f);
    }
}
