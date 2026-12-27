namespace ArcCreate.Contraptions.Geometry;

internal static class Angles
{
    private const float FullTurn = 360.0f;
    private const float HalfTurn = 180.0f;

    internal static float Shortest(float from, float to)
    {
        float difference = (to - from) % FullTurn;
        if (difference >= HalfTurn)
            return difference - FullTurn;
        return difference < -HalfTurn ? difference + FullTurn : difference;
    }
}
