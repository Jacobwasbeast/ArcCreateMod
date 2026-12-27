using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcCreate.Screens.Boards;

internal sealed class BoardInventory
{
    internal const int Across = 9;
    private const int BackpackRows = 3;
    private const float HotbarGap = 4.0f;
    private const float FadedOpacity = 0.35f;

    private readonly int _kind;

    internal BoardInventory(int kind)
    {
        _kind = kind;
    }

    internal static float GetHeight(float cell) => (BackpackRows + 1) * cell + HotbarGap;

    internal void Arrange(BoardCells cells, float x, float y, float cell)
    {
        for (int slot = 0; slot < Inventory.InventorySize; slot++)
        {
            int row = slot / Across;
            float top = row == 0 ? y + BackpackRows * cell + HotbarGap : y + (row - 1) * cell;
            cells.Add(new BoardCell(_kind, slot, x + slot % Across * cell, top, cell, cell));
        }
    }

    internal static ItemInstance Get(Player player, BoardCell cell) => player.Inventory.GetItem((uint)cell.Index);

    internal static void Draw(MenuPainter painter, BoardPen pen, BoardCell cell, bool isFocused, Player player,
        bool isUsable = true)
    {
        ItemInstance item = Get(player, cell);
        pen.Slot(painter, cell, isFocused, item, item.GetCount() > 1 ? item.GetCount() : BoardPen.NoCount,
            isUsable ? 1.0f : FadedOpacity);
    }
}
