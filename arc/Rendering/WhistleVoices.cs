using System;
using System.Collections.Generic;
using Arc.Api.Client.Sound;
using ArcCreate.Steam;
using ArcCreate.Steam.Whistles;
using ConsolesForever.Core;
using ConsolesForever.Sounds;

namespace ArcCreate.Rendering;

internal static class WhistleVoices
{
    private const float FadeStep = 0.25f;
    private const float StartVolume = 0.05f;
    private const float ChiffVolume = 0.175f;
    private const float SmallChiffPitch = 0.75f;
    private const float ChiffRange = 16.0f;

    private static readonly Dictionary<BlockPos, SoundLoop> s_voices = new();

    internal static void Sustain(WhistleBlockEntity whistle)
    {
        BlockPos pos = whistle.Pos;
        if (s_voices.TryGetValue(pos, out SoundLoop voice) && !voice.IsStopped() && !voice.IsComplete() &&
            voice.GetSound() == whistle.Size.Sound)
            return;
        s_voices[pos] = Start(whistle);
        float pitch = whistle.Size == WhistleSize.Small ? whistle.Pitch + SmallChiffPitch : whistle.Pitch;
        whistle.Level.PlayLocalSound(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, CreateSteam.ChiffSound,
            SoundSource.Records, ChiffVolume, pitch, false, ChiffRange);
    }

    private static SoundLoop Start(WhistleBlockEntity whistle)
    {
        SoundEvent sound = whistle.Size.Sound;
        float volume = StartVolume;
        return SoundLoop.Play(whistle, sound, SoundSource.Records, loop =>
        {
            bool isHeard = whistle.IsBlowing && whistle.Size.Sound == sound;
            loop.Volume = volume;
            loop.Pitch = whistle.Pitch;
            volume = isHeard ? Math.Min(1.0f, volume + FadeStep) : volume - FadeStep;
            if (volume > 0.0f)
                return;
            loop.Stop();
            if (s_voices.TryGetValue(whistle.Pos, out SoundLoop current) && current == loop)
                s_voices.Remove(whistle.Pos);
        });
    }
}
