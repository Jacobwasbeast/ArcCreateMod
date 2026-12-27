using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;

namespace ArcCreate.Ponder.Elements;

internal sealed class TextWindow : WindowElement
{
    internal string Key { get; private set; }
    internal string NeutralKey => SceneBuilder.NeutralKey(Key);
    internal Palette Colour { get; private set; } = Palette.White;
    internal bool IsNearTarget { get; private set; }
    internal int FreeHeight { get; private set; }

    internal void SetKey(string key) => Key = key;

    internal void SetColour(Palette colour) => Colour = colour;

    internal void MoveNearTarget() => IsNearTarget = true;

    internal void PointAt(Vector3d target) => Target = target;

    internal void PlaceFreely(int height) => FreeHeight = height;
}
