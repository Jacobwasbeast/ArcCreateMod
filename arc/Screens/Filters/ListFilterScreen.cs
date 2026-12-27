using System.Collections.Generic;
using ArcCreate.Logistics.Filters;
using ArcCreate.Logistics.Filters.Menus;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Entities.Players;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Filters;

public sealed class ListFilterScreen : FilterScreen<ListFilterMenu>
{
    private const SceneSection Deny = FilterSections.Button + ListFilterMenu.DenyButton;
    private const SceneSection Data = FilterSections.Button + ListFilterMenu.DataButton;
    private const SceneSection Clear = FilterSections.Button + FilterMenu.ClearButton;
    private const int Columns = 9;
    private const int Rows = ListFilter.Size / Columns;
    private const float ButtonDrop = Rows * StageSlot + 10.0f;
    private const float DenyWidth = 142.0f;
    private const float DataWidth = 148.0f;

    internal ListFilterScreen(ListFilterMenu handler, Inventory inventory, string title) : base(handler, inventory,
        title)
    {
        Open();
    }

    protected override float BodyHeight => ButtonDrop + ButtonHeight;

    private string DenyKey => FilterText.GetListKey(handler.Denies);
    private string DataKey => FilterText.GetDataKey(handler.RespectsData);

    protected override void LayoutBody()
    {
        StageSlots(FilterSections.Ghosts, ListX, BodyY, Columns, Rows, StageSlot);
        float top = BodyY + ButtonDrop;
        float bottom = top + ButtonHeight;
        float dataX = ListX + DenyWidth + ButtonGap;
        StageButton(Deny, ListX, top, ListX + DenyWidth, bottom);
        StageButton(Data, dataX, top, dataX + DataWidth, bottom);
        StageButton(Clear, dataX + DataWidth + ButtonGap, top, ListRight, bottom);
    }

    protected override void DrawBody(MenuPainter painter)
    {
        DrawSection(painter, FilterSections.Ghosts);
        DrawButton(painter, Deny, L10N.GetString(DenyKey), true);
        DrawButton(painter, Data, L10N.GetString(DataKey), true);
        DrawButton(painter, Clear, L10N.GetString(ClearText), true);
    }

    protected override void PressButton(SceneSection section) => Press(section - FilterSections.Button);

    protected override bool IsChoice(SceneSection section) => section is Deny or Data or Clear;

    public override List<HtmlString> GetSectionHoverText(SceneSection section)
    {
        string key = section switch
        {
            Deny => DenyKey,
            Data => DataKey,
            _ => null
        };
        return key == null
            ? null
            : HintText.Make(L10N.GetString(key), L10N.GetString(FilterText.GetDescriptionKey(key)));
    }
}
