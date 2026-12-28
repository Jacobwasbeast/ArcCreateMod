using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Elements;

namespace ArcCreate.Ponder.Building;

internal sealed class TextSettings
{
    private readonly SceneBuilder _scene;
    private readonly TextWindow _window;

    internal TextSettings(SceneBuilder scene, TextWindow window)
    {
        _scene = scene;
        _window = window;
    }

    internal TextSettings Text()
    {
        _window.SetKey(_scene.NextTextKey());
        return this;
    }

    internal TextSettings SharedText(string name)
    {
        _window.SetKey(SceneBuilder.SharedKey(name));
        return this;
    }

    internal TextSettings PointAt(Vector3d target)
    {
        _window.PointAt(target);
        return this;
    }

    internal TextSettings PlaceNearTarget()
    {
        _window.MoveNearTarget();
        return this;
    }

    internal TextSettings Independent(int height = 0)
    {
        _window.PlaceFreely(height);
        return this;
    }

    internal TextSettings ColorCode(Palette colour)
    {
        _window.SetColour(colour);
        return this;
    }

    internal TextSettings AttachKeyFrame()
    {
        _scene.AddLazyKeyframe();
        return this;
    }
}
