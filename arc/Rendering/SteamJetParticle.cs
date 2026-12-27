using System;
using Arc.Api.Client.Particles;
using ConsolesForever.Client.Particles;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering;

internal sealed class SteamJetParticle : Particle
{
    private const int ItemAtlas = 2;
    private const int Life = 21;
    private const float HalfWidth = 0.375f;
    private const float Length = HalfWidth * 2.0f;
    private const int Blades = 4;
    private const float QuarterTurn = MathF.PI / 2.0f;

    private readonly ISpriteProvider _sprites;
    private readonly Vec3 _along;
    private readonly Vec3[] _blades = new Vec3[Blades];

    internal SteamJetParticle(Level level, Vec3 from, Vec3 towards, ISpriteProvider sprites)
        : base(level, from.X, from.Y, from.Z)
    {
        _sprites = sprites;
        Lifetime = Life;
        double across = Math.Sqrt(towards.X * towards.X + towards.Z * towards.Z);
        float yaw = (float)Math.Atan2(towards.X, towards.Z) - MathF.PI;
        float pitch = (float)Math.Atan2(towards.Y, across) - QuarterTurn;
        float roll = Random.NextFloat() * MathF.Tau;
        _along = Turn(0.0f, Length, 0.0f, pitch, yaw);
        for (int i = 0; i < Blades; i++)
        {
            (float sin, float cos) = MathF.SinCos(roll + QuarterTurn * i);
            _blades[i] = Turn(HalfWidth * cos, 0.0f, -HalfWidth * sin, pitch, yaw);
        }

        ShowFrame();
    }

    public override ulong GetType() => ParticleKind.Particle;

    public override int GetParticleTexture() => ItemAtlas;

    public override void Tick()
    {
        if (Age++ >= Lifetime)
        {
            Remove();
            return;
        }

        ShowFrame();
        if (Age > Lifetime / 2)
            SetAlpha(1.0f - (Age - Lifetime / 2) / (float)Lifetime);
    }

    public override void Render(BufferBuilder buffer, Entity camera, float partialTicks, float xa, float ya, float za,
        float xa2, float za2)
    {
        double x = X - XOff;
        double y = Y - YOff;
        double z = Z - ZOff;
        float left = Sprite.GetU1(false);
        float right = Sprite.GetU0(false);
        float top = Sprite.GetV0(false);
        float bottom = Sprite.GetV1(false);
        buffer.SetColor(Red, Green, Blue, Alpha);
        buffer.Tex2(GetLightColor(partialTicks));
        foreach (Vec3 blade in _blades)
        {
            buffer.VertexUV((float)(x - blade.X), (float)(y - blade.Y), (float)(z - blade.Z), left, bottom);
            buffer.VertexUV((float)(x - blade.X + _along.X), (float)(y - blade.Y + _along.Y),
                (float)(z - blade.Z + _along.Z), left, top);
            buffer.VertexUV((float)(x + blade.X + _along.X), (float)(y + blade.Y + _along.Y),
                (float)(z + blade.Z + _along.Z), right, top);
            buffer.VertexUV((float)(x + blade.X), (float)(y + blade.Y), (float)(z + blade.Z), right, bottom);
        }
    }

    private void ShowFrame() => SetSprite(_sprites.GetSprite(Math.Min(Age, Lifetime), Lifetime));

    private static Vec3 Turn(float x, float y, float z, float pitch, float yaw)
    {
        (float sinPitch, float cosPitch) = MathF.SinCos(pitch);
        (float sinYaw, float cosYaw) = MathF.SinCos(yaw);
        float height = y * cosPitch - z * sinPitch;
        float depth = y * sinPitch + z * cosPitch;
        return new Vec3(x * cosYaw + depth * sinYaw, height, depth * cosYaw - x * sinYaw);
    }
}
