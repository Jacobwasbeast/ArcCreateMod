using ConsolesForever.Sounds;

namespace ArcCreate.Soundscapes;

internal sealed class NoiseLayer
{
    internal NoiseLayer(SoundEvent sound, float volume, float pitch, int interval)
    {
        Sound = sound;
        Volume = volume;
        Pitch = pitch;
        Interval = interval;
    }

    internal SoundEvent Sound { get; }
    internal float Volume { get; }
    internal float Pitch { get; }
    internal int Interval { get; }
}
