using Arc.Api.Client.Particles;
using ArcCreate.Fans;
using ArcCreate.Fans.Treatments;
using ConsolesForever.Client.Particles;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering;

internal sealed class AirFlowParticle : Particle
{
    private const int ItemAtlas = 2;
    private const int Lifespan = 40;
    private const float SizeScale = 0.75f;
    private const float Spread = 0.25f;
    private const float Leeway = 0.25f;
    private const float PlainShade = 0xEE / 255.0f;
    private const float PlainAlpha = 0.25f;
    private const double Pace = 1.0 / 16.0;
    private const int Frames = 8;
    private const int TreatedFrames = 3;
    private const int FrameJitter = 4;

    private readonly FanBlockEntity _fan;
    private readonly ISpriteProvider _sprites;

    internal AirFlowParticle(Level level, FanBlockEntity fan, double x, double y, double z, ISpriteProvider sprites)
        : base(level, x, y, z)
    {
        _fan = fan;
        _sprites = sprites;
        Lifetime = Lifespan;
        Size *= SizeScale;
        X = Xo = x + Scatter();
        Y = Yo = y + Scatter();
        Z = Zo = z + Scatter();
        LookPlain(Frames - 1);
    }

    public override ulong GetType() => ParticleKind.Particle;

    public override int GetParticleTexture() => ItemAtlas;

    public override bool IsSemiTransparent() => true;

    public override void Tick()
    {
        Xo = X;
        Yo = Y;
        Zo = Z;
        AirCurrent current = _fan.Current;
        if (Age++ >= Lifetime || _fan.IsRemoved() || current.Reach == 0.0f)
        {
            Remove();
            return;
        }

        double distance = current.DistanceTo(X, Y, Z);
        if (distance < -Leeway || distance > current.Reach + Leeway)
        {
            Remove();
            return;
        }

        double pace = (current.Reach - distance + 1.0) * Pace;
        Xd = current.Flow.StepX * pace;
        Yd = current.Flow.StepY * pace;
        Zd = current.Flow.StepZ * pace;
        if (current.TreatmentAt(distance) is { } treatment)
            Look(treatment.Look);
        else
            LookPlain((int)(distance / current.Reach * Frames) + Random.NextInt(FrameJitter));
        X += Xd;
        Y += Yd;
        Z += Zd;
    }

    private void LookPlain(int frame)
    {
        SetColor(PlainShade, PlainShade, PlainShade);
        SetAlpha(PlainAlpha);
        SetSprite(_sprites.GetSprite(System.Math.Clamp(frame, 0, Frames - 1), Frames - 1));
    }

    private void Look(AirLook look)
    {
        float mix = Random.NextFloat();
        SetColor(Mix(look, 16, mix), Mix(look, 8, mix), Mix(look, 0, mix));
        SetAlpha(look.Alpha);
        SetSprite(_sprites.GetSprite(Random.NextInt(TreatedFrames), Frames - 1));
        foreach (AirSpark spark in look.Sparks)
            if (Random.NextFloat() < spark.Chance)
                AirParticles.Show(Level, spark.Type, X, Y, Z, Xd * spark.Speed, Yd * spark.Speed, Zd * spark.Speed);
    }

    private static float Mix(AirLook look, int shift, float mix)
    {
        int from = look.From >> shift & 0xFF;
        int to = look.To >> shift & 0xFF;
        return (from + (to - from) * mix) / 255.0f;
    }

    private float Scatter() => (Random.NextFloat() - 0.5f) * 2.0f * Spread;
}
