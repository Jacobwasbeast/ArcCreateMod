using Arc.Api.Client.Particles;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Kinetics;
using ConsolesForever.Client.Particles;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering;

internal sealed class SpinRingParticle : Particle
{
    private const int ItemAtlas = 2;
    private const int ExtraLife = 32;
    private const float SizeScale = 0.75f;
    private const float Growth = 0.1f;
    private const float ColourChase = 0.2f;
    private const float HalfTurn = 180.0f;
    private const int Frames = 8;

    private readonly ISpriteProvider _sprites;
    private readonly Vector3d _origin;
    private readonly DirectionAxis _axis;
    private readonly float _speed;
    private readonly float _goal;
    private readonly int _colour;
    private float _radius;

    internal SpinRingParticle(Level level, Vector3d origin, DirectionAxis axis, int colour, float speed, float from,
        float to, int life, ISpriteProvider sprites) : base(level, origin.X, origin.Y, origin.Z)
    {
        _sprites = sprites;
        _origin = origin;
        _axis = axis;
        _colour = colour;
        _speed = speed;
        _radius = from;
        _goal = to;
        Lifetime = life + Random.NextInt(ExtraLife);
        Size *= SizeScale;
        SetColor(Lighten(16), Lighten(8), Lighten(0));
        ShowFrame();
        Place();
        Xo = X;
        Yo = Y;
        Zo = Z;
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

        ShowFrame();
        if (Age > Lifetime / 2)
        {
            SetAlpha(1.0f - (Age - Lifetime / 2) / (float)Lifetime);
            SetColor(Chase(Red, 16), Chase(Green, 8), Chase(Blue, 0));
        }

        Place();
        _radius += (_goal - _radius) * Growth;
    }

    private void Place()
    {
        float angle = RotationClock.Ticks * _speed % RotationClock.FullTurn -
                      _speed / 2.0f * Age * (Age / (float)Lifetime);
        if (_speed < 0.0f && _axis == DirectionAxis.Y)
            angle += HalfTurn;
        Vector3d arm = _axis == DirectionAxis.Y ? new Vector3d(_radius, 0.0, 0.0) : new Vector3d(0.0, _radius, 0.0);
        Vector3d at = _origin + arm.Rotate(angle, _axis);
        X = at.X;
        Y = at.Y;
        Z = at.Z;
    }

    private void ShowFrame() => SetSprite(_sprites.GetSprite(System.Math.Min(Age * Frames / Lifetime, Frames - 1),
        Frames - 1));

    private float Lighten(int shift) => ((_colour >> shift & 0xFF) / 255.0f + 1.0f) / 2.0f;

    private float Chase(float now, int shift) => now + ((_colour >> shift & 0xFF) / 255.0f - now) * ColourChase;
}
