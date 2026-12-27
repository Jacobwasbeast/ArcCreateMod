using ArcCreate.Equipment.Clipboards;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Items;
using ConsolesForever.Sounds;

namespace ArcCreate.Screens.Boards;

internal abstract class AddressBoardScene : BoardScene
{
    protected const string SavedKey = "arccreate.address.saved";
    private const float SavedGap = 2.0f;

    private static readonly ItemInstance s_clipboard = new(CreateClipboards.Clipboard);

    private readonly SavedAddresses _saved;

    protected AddressBoardScene(int pad, UILayer layer) : base(pad, layer)
    {
        _saved = new SavedAddresses(Player);
    }

    protected void ArrangeAddress(int field, int savedButton, float x, float y, float width, float height)
    {
        if (_saved.HasAny)
        {
            width -= height + SavedGap;
            Cells.Add(new BoardCell(savedButton, 0, x + width + SavedGap, y, height, height));
        }

        Cells.Add(new BoardCell(field, 0, x, y, width, height));
    }

    protected void DrawSaved(MenuPainter painter, BoardCell cell)
    {
        DrawButton(painter, cell, "");
        Pen.Item(cell, s_clipboard, BoardPen.NoCount);
    }

    protected string PickSaved(string current)
    {
        Play(SoundEvents.UIPress);
        return _saved.GetNext(current);
    }
}
