using System;
using ConsolesForever.Sounds;

namespace ArcCreate.Decoration.Clocks;

internal sealed class ClockShow
{
    internal const int FirstPhase = 30;
    internal const int LastPhase = 60;
    internal const int Length = 100;
    private const int LongStep = 15;
    private const int ShortStep = 3;
    private const float DoorTicks = 5.0f;
    private const float CreeperPitch = 3.0f;

    private readonly Func<SoundEvent> _sound;

    private ClockShow(int id, string figure, Func<SoundEvent> sound, float pitch, int step)
    {
        Id = id;
        Figure = figure;
        _sound = sound;
        Pitch = pitch;
        Step = step;
    }

    internal static ClockShow Pig { get; } = new(0, "pig", () => SoundEvents.PigAmbient, 1.0f, LongStep);
    internal static ClockShow Creeper { get; } =
        new(1, "creeper", () => SoundEvents.CreeperHurt, CreeperPitch, LongStep);

    internal static ClockShow Surprise { get; } =
        new(2, "creeper", () => SoundEvents.CreeperHurt, CreeperPitch, ShortStep);

    internal static ClockShow[] All { get; } = { Pig, Creeper, Surprise };

    internal int Id { get; }
    internal string Figure { get; }
    internal float Pitch { get; }
    internal int Step { get; }
    internal SoundEvent Sound => _sound();

    internal float GetOpening(float time)
    {
        float opening = 0.0f;
        int third = Step / 3;
        for (int phase = FirstPhase; phase <= LastPhase; phase += Step)
        {
            float local = time - phase;
            if (local < -third)
                break;
            if (local < 0.0f)
                opening = (local + DoorTicks) / DoorTicks;
            else if (local < third)
                opening = 1.0f;
            else if (local < 2 * third)
                opening = 1.0f - (local - DoorTicks) / DoorTicks;
        }

        return opening;
    }
}
