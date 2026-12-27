namespace ArcCreate.Rendering;

internal static class Jitter
{
    internal static float Next(ref uint seed)
    {
        seed = seed * 1664525u + 1013904223u;
        return (seed >> 16) / 65535.0f;
    }
}
