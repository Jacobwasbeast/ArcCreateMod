using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Elements;

internal sealed class InputWindow : WindowElement
{
    internal InputWindow(Vector3d target, PointFrom side)
    {
        Target = target;
        Side = side;
    }

    internal PointFrom Side { get; }
    internal InputKind Kind { get; private set; }
    internal bool NeedsSneaking { get; private set; }
    internal bool NeedsControl { get; private set; }
    internal ItemInstance Item { get; private set; } = ItemInstance.Empty;
    internal SceneIcon Icon { get; private set; }

    internal void SetKind(InputKind kind) => Kind = kind;

    internal void Sneak() => NeedsSneaking = true;

    internal void HoldControl() => NeedsControl = true;

    internal void SetItem(ItemInstance item) => Item = item;

    internal void SetIcon(SceneIcon icon) => Icon = icon;
}
