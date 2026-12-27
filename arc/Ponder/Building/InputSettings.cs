using ArcCreate.Ponder.Elements;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Building;

internal sealed class InputSettings
{
    private readonly InputWindow _window;

    internal InputSettings(InputWindow window)
    {
        _window = window;
    }

    internal InputSettings RightClick()
    {
        _window.SetKind(InputKind.Use);
        return this;
    }

    internal InputSettings LeftClick()
    {
        _window.SetKind(InputKind.Attack);
        return this;
    }

    internal InputSettings Scroll()
    {
        _window.SetKind(InputKind.Scroll);
        return this;
    }

    internal InputSettings WhileSneaking()
    {
        _window.Sneak();
        return this;
    }

    internal InputSettings WhileControl()
    {
        _window.HoldControl();
        return this;
    }

    internal InputSettings WithItem(ItemInstance item)
    {
        _window.SetItem(item);
        return this;
    }

    internal InputSettings Showing(SceneIcon icon)
    {
        _window.SetIcon(icon);
        return this;
    }
}
