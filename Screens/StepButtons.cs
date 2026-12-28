using ConsolesForever.Client.Gui.Components;

namespace ArcCreate.Screens;

internal sealed class StepButtons
{
    internal const float Room = Gap + Size * 2.0f + Between;

    private const float Gap = 3.0f;
    private const float Between = 1.0f;
    private const float Size = 18.0f;
    private const int HoldDelay = 8;

    private readonly MenuLegacyList _list;
    private readonly int _rows;
    private float _pointerX;
    private float _pointerY;
    private int _held;

    internal StepButtons(MenuLegacyList list, int rows)
    {
        _list = list;
        _rows = rows;
    }

    private float Left => _list.X + _list.Width + Gap;

    internal void Draw(MenuPainter painter)
    {
        for (int row = 0; row < _rows; row++)
        {
            bool isEnabled = _list.Items[row].Enabled;
            DrawButton(painter, row, -1, "-", isEnabled);
            DrawButton(painter, row, 1, "+", isEnabled);
        }
    }

    internal void MoveTo(float x, float y)
    {
        _pointerX = x;
        _pointerY = y;
    }

    internal bool Find(float x, float y, out int row, out int step)
    {
        row = (int)((y - _list.Y) / _list.Step(MenuLegacyListKind.Slider));
        step = x < Left + Size ? -1 : 1;
        return y >= _list.Y && row < _rows && x >= Left && x < Left + Size * 2.0f + Between &&
               _list.Items[row].Enabled;
    }

    internal bool Press(float x, float y, out int row, out int step)
    {
        _held = 0;
        return Find(x, y, out row, out step);
    }

    internal bool Hold(float x, float y, out int row, out int step)
    {
        return Find(x, y, out row, out step) && ++_held > HoldDelay;
    }

    private void DrawButton(MenuPainter painter, int row, int step, string label, bool isEnabled)
    {
        float x = step < 0 ? Left : Left + Size + Between;
        float y = _list.Y + row * _list.Step(MenuLegacyListKind.Slider);
        bool isPointedAt = Find(_pointerX, _pointerY, out int foundRow, out int foundStep) && foundRow == row &&
                           foundStep == step;
        _list.Art.Button(painter, x, y, x + Size, y + _list.Step(MenuLegacyListKind.Slider) - Between, isPointedAt,
            isEnabled, label, 1.0f);
    }
}
