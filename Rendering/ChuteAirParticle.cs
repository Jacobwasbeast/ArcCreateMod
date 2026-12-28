using System;
using Arc.Api.Client.Particles;
using ConsolesForever.Client.Particles;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering;

internal sealed class ChuteAirParticle : Particle
{
    private const int ItemAtlas = 2;
    private const int LongestLife = 60;
    private const int Frames = 8;
    private const float SizeScale = 0.75f;
    private const float FaintAlpha = 0.25f;
    private const float WidestTwirl = 1.0f / 6.0f;
    private const float Twirls = 2.0f;

    private readonly ISpriteProvider _sprites;
    private readonly Vec3 _from;
    private readonly Vec3 _path;
    private readonly float _drag;
    private readonly float _twirl;
    private readonly float _twirlStart;
    private readonly bool _twirlsAlongX;

    internal ChuteAirParticle(Level level, Vec3 from, Vec3 path, float drag, float speed, ISpriteProvider sprites)
        : base(level, from.X, from.Y, from.Z)
    {
        _sprites = sprites;
        _from = from;
        _path = path;
        _drag = drag;
        _twirl = Random.NextFloat() * WidestTwirl;
        _twirlStart = Random.NextFloat() * MathF.Tau;
        _twirlsAlongX = Random.NextInt(2) == 0;
        double length = Math.Sqrt(path.X * path.X + path.Y * path.Y + path.Z * path.Z);
        Lifetime = Math.Min((int)(length / speed), LongestLife);
        Size *= SizeScale;
        SetAlpha(FaintAlpha);
        SetSprite(_sprites.GetSprite(Frames - 1, Frames - 1));
    }

    public override ulong GetType() => ParticleKind.Particle;

    public override int GetParticleTexture() => ItemAtlas;

    public override bool IsSemiTransparent() => true;

    public override void Tick()
    {
        Xo = X;
        Yo = Y;
        Zo = Z;
        if (Age++ >= Lifetime)
        {
            Remove();
            return;
        }

        float progress = MathF.Pow((float)Age / Lifetime, _drag);
        (float sin, float cos) = MathF.SinCos(progress * Twirls * MathF.Tau + _twirlStart);
        X = _from.X + _path.X * progress + (_twirlsAlongX ? sin * _twirl : 0.0f);
        Y = _from.Y + _path.Y * progress + cos * _twirl;
        Z = _from.Z + _path.Z * progress + (_twirlsAlongX ? 0.0f : sin * _twirl);
        SetSprite(_sprites.GetSprite(Math.Min(Age, Lifetime), Lifetime));
    }
}
