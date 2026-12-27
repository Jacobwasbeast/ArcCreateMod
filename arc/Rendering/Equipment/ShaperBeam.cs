using System;
using System.Collections.Generic;
using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Networking;
using Arc.Api.Client.Rendering;
using Arc.Api.Networking;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Equipment;
using ArcCreate.Equipment.Worldshaping;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Rendering.Equipment;

internal sealed class ShaperBeam
{
    private const int Color = 0xFFFFFF;
    private const int Opaque = 255;
    private const float Width = 1.0f / 8.0f;
    private const float Fading = 0.6f;
    private const float Weakest = 0.1f;
    private const int Sparks = 10;
    private const double Spread = 0.2;
    private const float Volume = 0.1f;
    private const float MainPitch = 0.1f;
    private const float OffPitch = 0.9f;

    private static readonly List<ShaperBeam> s_beams = new();

    private readonly Vector3d _from;
    private readonly Vector3d _to;
    private float _strength = 1.0f;

    private ShaperBeam(Vector3d from, Vector3d to)
    {
        _from = from;
        _to = to;
    }

    internal static void Register()
    {
        ClientPlayNetworking.RegisterGlobalReceiver(ShaperChannel.Beam,
            (client, handler, buffer, sender) => Show(handler.Level, buffer));
        ClientTickEvents.EndClientTick.Register(Fade);
        WorldRenderEvents.AfterEntities.Register(Draw);
    }

    private static void Show(Level level, PacketByteBuf buffer)
    {
        var hand = (InteractionHand)buffer.ReadVarInt();
        var from = new Vector3d(buffer.ReadDouble(), buffer.ReadDouble(), buffer.ReadDouble());
        var to = new Vector3d(buffer.ReadDouble(), buffer.ReadDouble(), buffer.ReadDouble());
        s_beams.Add(new ShaperBeam(from, to));
        level.PlayLocalSound(from.X, from.Y, from.Z, SoundEvents.NoteBasedrum, SoundSource.Players, Volume,
            hand == InteractionHand.MainHand ? MainPitch : OffPitch, false, EquipmentSounds.Range);
        for (int i = 0; i < Sparks; i++)
        {
            level.AddParticle(ParticleType.ParticleEndRod, to.X, to.Y, to.Z, Scatter(level), Scatter(level),
                Scatter(level), Array.Empty<int>());
            level.AddParticle(ParticleType.ParticleFireworksSpark, to.X + Scatter(level), to.Y + Scatter(level),
                to.Z + Scatter(level), 0.0, 0.0, 0.0, Array.Empty<int>());
        }
    }

    private static double Scatter(Level level) => (level.Random.NextDouble() - 0.5) * Spread;

    private static void Fade(Minecraft game)
    {
        for (int i = s_beams.Count - 1; i >= 0; i--)
        {
            s_beams[i]._strength *= Fading;
            if (s_beams[i]._strength < Weakest)
                s_beams.RemoveAt(i);
        }
    }

    private static void Draw(WorldRenderContext context)
    {
        if (s_beams.Count == 0)
            return;
        BufferBuilder buffer = Beams.Begin(context, Color, Opaque);
        foreach (ShaperBeam beam in s_beams)
        {
            Vector3d tail = beam._from + (beam._to - beam._from) * (1.0 - beam._strength);
            Beams.Add(buffer, new Vec3(tail.X, tail.Y, tail.Z), new Vec3(beam._to.X, beam._to.Y, beam._to.Z),
                beam._strength * Width);
        }

        Beams.End();
    }
}
