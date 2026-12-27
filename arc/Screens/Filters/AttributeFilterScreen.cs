using System.Collections.Generic;
using Arc.Api.Client.Networking;
using ArcCreate.Logistics.Filters;
using ArcCreate.Logistics.Filters.Attributes;
using ArcCreate.Logistics.Filters.Menus;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Platform;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Filters;

public sealed class AttributeFilterScreen : FilterScreen<AttributeFilterMenu>
{
    private const SceneSection Clear = FilterSections.Button + FilterMenu.ClearButton;
    private const SceneSection Mode = FilterSections.Button + AttributeFilterMenu.ModeButton;
    private const SceneSection Add = Mode + 1;
    private const SceneSection AddOpposite = Mode + 2;
    private const string AddText = "arccreate.filter.add";
    private const string AddOppositeText = "arccreate.filter.add_opposite";
    private const int OfferedRows = FilterSections.Chosen - FilterSections.Offered;
    private const int ChosenRows = FilterSections.End - FilterSections.Chosen;
    private const float OfferedDrop = StageSlot + 10.0f;
    private const float AddWidth = 110.0f;
    private const float ModeWidth = 250.0f;

    private readonly TextList _offered;
    private readonly TextList _chosen;
    private List<ItemAttribute> _attributes = new();
    private ItemInstance _scanned = ItemInstance.Empty;

    internal AttributeFilterScreen(AttributeFilterMenu handler, Inventory inventory, string title) : base(handler,
        inventory, title)
    {
        _offered = new TextList(this, FilterSections.Offered);
        _chosen = new TextList(this, FilterSections.Chosen);
        ListChosen();
        Open();
    }

    protected override float BodyHeight => ModeDrop + ButtonHeight;

    private float ChosenLabelDrop => OfferedDrop + _offered.Height + 8.0f;
    private float ChosenDrop => ChosenLabelDrop + DefaultStageLabel + 4.0f;
    private float ModeDrop => ChosenDrop + _chosen.Height + 10.0f;
    private string ModeKey => FilterText.GetModeKey(handler.Mode);
    private ItemAttribute Picked => _offered.Selected < 0 ? null : _attributes[_offered.Selected];
    private bool CanAdd => Picked is { } attribute && handler.CanAdd(attribute);

    public override void Layout()
    {
        int hiddenRows = SplitLayout ? 1 : 0;
        _offered.Rows = OfferedRows - hiddenRows;
        _chosen.Rows = ChosenRows - hiddenRows;
        base.Layout();
    }

    protected override void LayoutBody()
    {
        StageSlots(FilterSections.Ghosts, ListX, BodyY, 1, 1, StageSlot);
        float addX = ListX + StageSlot + ButtonGap;
        StageButton(Add, addX, BodyY, addX + AddWidth, BodyY + ButtonHeight);
        StageButton(AddOpposite, addX + AddWidth + ButtonGap, BodyY, ListRight, BodyY + ButtonHeight);
        _offered.Layout(ListX, BodyY + OfferedDrop, ListRight);
        _chosen.Layout(ListX, BodyY + ChosenDrop, ListRight);
        float top = BodyY + ModeDrop;
        StageButton(Mode, ListX, top, ListX + ModeWidth, top + ButtonHeight);
        StageButton(Clear, ListX + ModeWidth + ButtonGap, top, ListRight, top + ButtonHeight);
    }

    protected override void DrawBody(MenuPainter painter)
    {
        DrawSection(painter, FilterSections.Ghosts);
        DrawButton(painter, Add, L10N.GetString(AddText), CanAdd);
        DrawButton(painter, AddOpposite, L10N.GetString(AddOppositeText), CanAdd);
        _offered.Draw(painter, FindHovered(), GetText("add_reference_item"));
        StageLabel(painter, GetText("selected_attributes"), ListX, BodyY + ChosenLabelDrop, ListRight, false);
        _chosen.Draw(painter, FindHovered(), GetText("no_selected_attributes"));
        DrawButton(painter, Mode, L10N.GetString(ModeKey), true);
        DrawButton(painter, Clear, L10N.GetString(ClearText), _chosen.Count > 0);
    }

    public override void Tick()
    {
        base.Tick();
        if (Menu == null)
            return;
        if (!ItemInstance.Matches(handler.Reference, _scanned, true))
            Scan();
        if (_chosen.Count != handler.Choices.Count)
            ListChosen();
    }

    public override bool HandleKeyDown(int pad, int action, bool repeat)
    {
        var pressed = (ControllerActionId)action;
        return _offered.HandleMove(CurrentSection, pressed) || _chosen.HandleMove(CurrentSection, pressed) ||
               base.HandleKeyDown(pad, action, repeat);
    }

    public override bool InterceptPointer(float x, float y, bool moved, uint clicks, int wheel)
    {
        bool isHeld = C4JInput.Instance.MenuPointerHeld(PlayerId);
        return _offered.HandlePointer(x, y, clicks, wheel, isHeld) ||
               _chosen.HandlePointer(x, y, clicks, wheel, isHeld);
    }

    public override bool TouchScrollsAt(float x, float y) => _offered.Contains(x, y) || _chosen.Contains(x, y);

    public override float TouchScrollStep() => TextList.RowHeight * StageScale;

    protected override void PressButton(SceneSection section)
    {
        if (_offered.FindIndex(section) is var index && index >= 0)
            _offered.Selected = index;
        else if (section is Add or AddOpposite)
            Choose(section == AddOpposite);
        else if (section is Mode or Clear)
            Press(section - FilterSections.Button);
    }

    protected override bool IsChoice(SceneSection section)
    {
        return section switch
        {
            Mode => true,
            Clear => _chosen.Count > 0,
            Add or AddOpposite => CanAdd,
            _ => _offered.FindIndex(section) >= 0
        };
    }

    public override List<HtmlString> GetSectionHoverText(SceneSection section)
    {
        Font font = Minecraft.GetInstance().Font;
        if ((_offered.FindTrimmed(section, font) ?? _chosen.FindTrimmed(section, font)) is { } line)
            return HintText.Make(line, "");
        return section switch
        {
            Mode => HintText.Make(L10N.GetString(ModeKey), L10N.GetString(FilterText.GetDescriptionKey(ModeKey))),
            Add when CanAdd => HintText.Make(GetText("add_attribute"), Picked.Describe(false)),
            AddOpposite when CanAdd => HintText.Make(GetText("add_inverted_attribute"), Picked.Describe(true)),
            _ => null
        };
    }

    private static string GetText(string key) => L10N.GetString(FilterText.AttributePrefix + key);

    private void Scan()
    {
        _scanned = handler.Reference.Copy();
        _attributes = AttributeKinds.FindAll(_scanned);
        _offered.Clear();
        foreach (ItemAttribute attribute in _attributes)
            _offered.Add(attribute.Describe(false));
        if (_attributes.Count > 0)
            _offered.Selected = 0;
    }

    private void ListChosen()
    {
        _chosen.Clear();
        foreach (AttributeChoice choice in handler.Choices)
            _chosen.Add(choice.Describe());
        _chosen.ShowLast();
    }

    private void Choose(bool isOpposite)
    {
        if (!CanAdd)
            return;
        var choice = new AttributeChoice(Picked, isOpposite);
        handler.Add(choice);
        ClientPlayNetworking.Send(Minecraft.GetInstance().LocalPlayers[PlayerId].PacketListener, FilterPackets.Choice,
            FilterPackets.Write(handler, choice));
    }
}
