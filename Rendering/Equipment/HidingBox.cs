namespace ArcCreate.Rendering.Equipment;

internal sealed class HidingBox
{
    internal HidingBox(int style)
    {
        Style = style;
    }

    internal int Style { get; }

    internal int UnusedTicks { get; set; }
}
