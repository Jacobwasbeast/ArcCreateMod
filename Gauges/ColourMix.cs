namespace ArcCreate.Gauges;

internal static class ColourMix
{
    internal static int Mix(int from, int to, float part)
    {
        return MixByte(from >> 16, to >> 16, part) << 16 | MixByte(from >> 8, to >> 8, part) << 8 |
               MixByte(from, to, part);
    }

    private static int MixByte(int from, int to, float part)
    {
        return (int)((from & 0xff) * (1.0f - part) + (to & 0xff) * part);
    }
}
