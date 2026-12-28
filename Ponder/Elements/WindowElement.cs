using ArcCreate.Contraptions.Geometry;

namespace ArcCreate.Ponder.Elements;

internal abstract class WindowElement : SceneElement
{
    protected WindowElement()
    {
        IsVisible = false;
        JumpToFade(0.0f);
    }

    internal Vector3d? Target { get; private protected set; }
}
