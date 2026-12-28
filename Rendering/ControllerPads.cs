namespace ArcCreate.Rendering;

internal static class ControllerPads
{
    internal const string Body = "item/linked_controller/item";
    internal const string PoweredBody = "item/linked_controller/powered";
    internal const string Button = "item/linked_controller/button";
    internal const float Travel = 0.75f * Pixel;
    private const float Pixel = 1.0f / 16.0f;

    private static readonly (float X, float Z)[] s_places =
    {
        (2.0f, 8.0f), (6.0f, 8.0f), (4.0f, 10.0f), (4.0f, 6.0f), (3.0f, 3.0f), (5.0f, 3.0f)
    };

    internal static (float X, float Z) GetPlace(int button)
    {
        return (s_places[button].X * Pixel, s_places[button].Z * Pixel);
    }
}
