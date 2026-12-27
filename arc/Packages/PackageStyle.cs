namespace ArcCreate.Packages;

internal sealed class PackageStyle
{
    private const float Pixels = 16.0f;

    internal PackageStyle(string name, int width, int height, float hookOffset, bool isRare)
    {
        Name = name;
        Width = width / Pixels;
        Height = height / Pixels;
        HookOffset = hookOffset / Pixels;
        IsRare = isRare;
        RiggingModel = "item/package/rigging_" + width + "x" + height;
    }

    internal string Name { get; }
    internal float Width { get; }
    internal float Height { get; }
    internal float HookOffset { get; }
    internal bool IsRare { get; }
    internal string RiggingModel { get; }
}
