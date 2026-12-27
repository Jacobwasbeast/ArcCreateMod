using ConsolesForever.Sounds;

namespace ArcCreate.Decoration.Copper;

internal sealed class CareLook
{
    internal CareLook(SoundEvent sound, float red, float green, float blue)
    {
        Sound = sound;
        Red = red;
        Green = green;
        Blue = blue;
    }

    internal SoundEvent Sound { get; }
    internal float Red { get; }
    internal float Green { get; }
    internal float Blue { get; }
}
