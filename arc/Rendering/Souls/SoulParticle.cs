using System;
using Arc.Api.Client.Particles;
using ArcCreate.Decoration.Bells;
using ConsolesForever.Client.Particles;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Souls;

internal sealed class SoulParticle : Particle
{
    internal const float BlockSize = 5.0f;
    internal const int FullBright = 0xF000F0;
    private const int ItemAtlas = 2;
    private const int TicksPerFrame = 2;
    private const int StartFrames = 17;
    private const int LoopFrames = 16;
    private const int EndFrames = 20;
    private const int Frames = StartFrames + LoopFrames + EndFrames;
    private const float Jitter = 5.0f;
    private const float JitterDrop = 4.0f;

    private readonly ISpriteProvider _sprites;
    private readonly int _startLength;
    private readonly int _loopLength;
    private readonly int _endLength;

    internal SoulParticle(Level level, double x, double y, double z, ISpriteProvider sprites) : base(level, x, y, z)
    {
        _sprites = sprites;
        Size = BlockSize;
        _startLength = Vary(StartFrames);
        _loopLength = LoopFrames * (1 + (int)(1.0f + Random.NextFloat() * 2.0f));
        _endLength = Vary(EndFrames);
        SetSprite(sprites.GetSprite(0, Frames - 1));
    }

    public override ulong GetType() => ParticleKind.Particle;

    public override int GetParticleTexture() => ItemAtlas;

    public override int GetLightColor(float partialTicks) => FullBright;

    public override void Tick()
    {
        int step = ++Age / TicksPerFrame;
        if (step >= _startLength + _loopLength + _endLength || !SoulPulses.IsDark(Level, new BlockPos(X, Y, Z)))
        {
            Remove();
            return;
        }

        SetSprite(_sprites.GetSprite(GetFrame(step), Frames - 1));
    }

    public override void Render(BufferBuilder buffer, Entity camera, float partialTicks, float xa, float ya, float za,
        float xa2, float za2)
    {
        float length = MathF.Sqrt(xa * xa + za * za);
        base.Render(buffer, camera, partialTicks, xa / length, 1.0f, za / length, 0.0f, 0.0f);
    }

    private int GetFrame(int step)
    {
        if (step < _startLength)
            return step * StartFrames / _startLength;
        step -= _startLength;
        if (step < _loopLength)
            return StartFrames + step % LoopFrames;
        return StartFrames + LoopFrames + (step - _loopLength) * EndFrames / _endLength;
    }

    private int Vary(int frames) => frames + (int)(Random.NextFloat() * Jitter - JitterDrop);
}
