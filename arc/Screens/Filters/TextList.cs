using System;
using System.Collections.Generic;
using ConsolesForever.Client.Gui;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Core;
using ConsolesForever.Platform;

namespace ArcCreate.Screens.Filters;

internal sealed class TextList
{
    internal const float RowHeight = 28.0f;
    private const float WellEdge = 3.0f;
    private const int NoRow = -1;
    private const float BarGap = 6.0f;
    private const float TextInset = 6.0f;
    private const float LabelRoom = 2.0f;
    private const uint SelectedFill = 0xFF5F5F5F;
    private const uint HoveredFill = 0xFFC6C6C6;
    private const uint SelectedText = 0xFFFFFFFF;

    private readonly UINativeContainerScene _scene;
    private readonly SceneSection _start;
    private readonly List<string> _lines = new();
    private float _x;
    private float _y;
    private float _right;
    private int _textWidth;
    private int _first;
    private bool _isDragging;

    internal TextList(UINativeContainerScene scene, SceneSection start)
    {
        _scene = scene;
        _start = start;
    }

    internal float Height => Rows * RowHeight + 2.0f * WellEdge;
    internal int Count => _lines.Count;
    internal int Rows { get; set; }
    internal int Selected { get; set; } = NoRow;

    private float RowsY => _y + WellEdge;
    private float BarX => _right - UINativeContainerScene.ScrollThumb;
    private float WellRight => BarX - BarGap;
    private float RowX => _x + WellEdge;
    private float RowRight => WellRight - WellEdge;
    private int First => Math.Min(_first, Hidden);
    private int Hidden => Math.Max(_lines.Count - Rows, 0);

    internal void Clear()
    {
        _lines.Clear();
        _first = 0;
        Selected = NoRow;
    }

    internal void Add(string line)
    {
        _lines.Add(line);
    }

    internal void ShowLast() => _first = Hidden;

    internal string FindTrimmed(SceneSection section, Font font)
    {
        int index = FindIndex(section);
        return index < 0 || font.Width(_lines[index]) <= _textWidth ? null : _lines[index];
    }

    internal int FindIndex(SceneSection section)
    {
        int row = section - _start;
        return row >= 0 && row < Rows && First + row < _lines.Count ? First + row : NoRow;
    }

    internal void Layout(float x, float y, float right)
    {
        _x = x;
        _y = y;
        _right = right;
        for (int row = 0; row < Rows && First + row < _lines.Count; row++)
            _scene.StageButton(_start + row, RowX, RowsY + row * RowHeight, RowRight, RowsY + (row + 1) * RowHeight);
    }

    internal void Draw(MenuPainter painter, SceneSection hovered, string emptyText)
    {
        _scene.StageWell(painter, _x, _y, WellRight, _y + Height, MenuLegacyArt.WellFill);
        _scene.StageScrollbar(painter, BarX, _y, _y + Height, Hidden == 0 ? 0.0f : First / (float)Hidden, Hidden > 0);
        if (_lines.Count == 0)
            _scene.StageLabel(painter, emptyText, RowX, _y + (Height - RowHeight) * 0.5f, RowRight, true);
        for (int row = 0; row < Rows && First + row < _lines.Count; row++)
            DrawRow(painter, row, hovered == _start + row);
    }

    internal bool HandlePointer(float x, float y, uint clicks, int wheel, bool isHeld)
    {
        if (_isDragging && isHeld)
        {
            Scroll(_scene.StageScrollFraction(y, _y, _y + Height));
            return true;
        }

        _isDragging = false;
        if (Hidden == 0 || !Contains(x, y))
            return false;
        if (wheel != 0)
        {
            Step(-wheel);
            return true;
        }

        _isDragging = (clicks & (uint)PcMenuClick.Primary) != 0 &&
                      _scene.StageContains(x, y, BarX, _y, _right, _y + Height);
        if (_isDragging)
            Scroll(_scene.StageScrollFraction(y, _y, _y + Height));
        return _isDragging;
    }

    internal bool Contains(float x, float y) => _scene.StageContains(x, y, _x, _y, _right, _y + Height);

    internal bool HandleMove(SceneSection section, ControllerActionId action)
    {
        int row = section - _start;
        if (row == 0 && action == ControllerActionId.MenuUp && First > 0)
            Step(-1);
        else if (row == Rows - 1 && action == ControllerActionId.MenuDown && First < Hidden)
            Step(1);
        else
            return false;
        return true;
    }

    private void Step(int rows) => _first = Math.Clamp(First + rows, 0, Hidden);

    private void Scroll(float fraction) => _first = (int)MathF.Round(fraction * Hidden);

    private void DrawRow(MenuPainter painter, int row, bool isHovered)
    {
        int index = First + row;
        bool isSelected = index == Selected;
        float top = RowsY + row * RowHeight;
        float textX = _scene.StageX(RowX + TextInset);
        float textRight = _scene.StageX(RowRight - TextInset);
        _textWidth = (int)(textRight - textX - LabelRoom);
        if (isSelected || isHovered)
            painter.Rect(_scene.StageX(RowX), _scene.StageY(top), _scene.StageX(RowRight),
                _scene.StageY(top + RowHeight), isSelected ? SelectedFill : HoveredFill);
        MenuLegacyArt.Label(painter, _lines[index], textX, _scene.StageY(top), textRight,
            _scene.StageY(top + RowHeight), false, 1.0f, isSelected ? SelectedText : MenuLegacyArt.DefaultLabel, 1.0f);
    }
}
