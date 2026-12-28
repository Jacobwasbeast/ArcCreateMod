using System.Collections.Generic;
using ArcCreate.Fluids;
using ArcCreate.Schematics.Files;
using ArcCreate.Schematics.Table;
using ArcCreate.Screens.Filters;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Platform;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Schematics;

public sealed class SchematicTableScreen : StationScreen<SchematicTableMenu>
{
    private const string Prefix = "create.gui.schematicTable.";
    private const SceneSection Upload = FirstButton;
    private const SceneSection FirstRow = Upload + 1;
    private const int Rows = 5;
    private const float RowGap = 10.0f;
    private const float SlotGap = 12.0f;
    private const float ButtonDrop = (StageSlot - ButtonHeight) / 2.0f;

    private readonly TextList _list;
    private readonly List<string> _files;
    private readonly EasedLevel _progress = new();

    internal SchematicTableScreen(SchematicTableMenu handler, Inventory inventory, string title) : base(handler,
        inventory, title)
    {
        SchematicFolder folder = SchematicFolder.Local;
        folder.Create();
        _files = folder.List();
        _list = new TextList(this, FirstRow) { Rows = Rows };
        foreach (string file in _files)
            _list.Add(SchematicNames.GetTitle(file));
        if (_files.Count > 0)
            _list.Selected = 0;
        Open();
    }

    protected override float BodyHeight => SlotDrop + StageSlot;
    protected override SceneSection EndSection => FirstRow + Rows;

    protected override string PanelTitle => L10N.GetString(handler.Table.IsUploading ? Prefix + "uploading" :
        handler.Table.Refusal.Length > 0 ? handler.Table.Refusal :
        IsFinished ? Prefix + "finished" : Prefix + "title");

    private float SlotDrop => _list.Height + RowGap;
    private float ButtonX => ListX + StageSlot + SlotGap;
    private float ButtonRight => ListRight - StageSlot - SlotGap;
    private bool IsFinished => !GetStationItem(SchematicTableBlockEntity.OutputSlot).IsEmpty();

    private bool CanUpload => !handler.Table.IsUploading && !IsFinished && _list.Selected >= 0 &&
                              !GetStationItem(SchematicTableBlockEntity.InputSlot).IsEmpty();

    protected override void LayoutBody()
    {
        _list.Layout(ListX, BodyY, ListRight);
        float top = BodyY + SlotDrop;
        StageStationSlot(SchematicTableBlockEntity.InputSlot, ListX, top);
        StageStationSlot(SchematicTableBlockEntity.OutputSlot, ListRight - StageSlot, top);
        StageButton(Upload, ButtonX, top + ButtonDrop, ButtonRight, top + ButtonDrop + ButtonHeight);
    }

    protected override void DrawBody(MenuPainter painter)
    {
        _list.Draw(painter, FindHovered(), L10N.GetString(Prefix + "noSchematics"));
        DrawSection(painter, FirstSlot + SchematicTableBlockEntity.InputSlot);
        DrawSection(painter, FirstSlot + SchematicTableBlockEntity.OutputSlot);
        if (handler.Table.IsUploading)
            DrawBar(painter, ButtonX, BodyY + SlotDrop + ButtonDrop, ButtonRight,
                BodyY + SlotDrop + ButtonDrop + ButtonHeight, _progress.Get(GameTicks.Partial),
                SchematicNames.GetTitle(handler.Table.Uploading));
        else
            DrawButton(painter, Upload, L10N.GetString("arccreate.schematic.upload"), CanUpload);
    }

    public override void Tick()
    {
        base.Tick();
        _progress.Aim(handler.Table.Progress);
        for (int i = 0; i < GameTicks.Elapsed; i++)
            _progress.Tick();
    }

    public override bool HandleKeyDown(int pad, int action, bool repeat)
    {
        return _list.HandleMove(CurrentSection, (ControllerActionId)action) ||
               base.HandleKeyDown(pad, action, repeat);
    }

    public override bool InterceptPointer(float x, float y, bool moved, uint clicks, int wheel)
    {
        return _list.HandlePointer(x, y, clicks, wheel, C4JInput.Instance.MenuPointerHeld(PlayerId));
    }

    public override bool TouchScrollsAt(float x, float y) => _list.Contains(x, y);

    public override float TouchScrollStep() => TextList.RowHeight * StageScale;

    protected override void PressButton(SceneSection section)
    {
        if (_list.FindIndex(section) is var index && index >= 0)
            _list.Selected = index;
        else if (section == Upload && CanUpload)
            SchematicSender.Send(PlayerId, _files[_list.Selected]);
    }

    protected override bool IsChoice(SceneSection section)
    {
        return section == Upload ? CanUpload : _list.FindIndex(section) >= 0;
    }

    public override List<HtmlString> GetSectionHoverText(SceneSection section)
    {
        return _list.FindTrimmed(section, Minecraft.GetInstance().Font) is { } line ? HintText.Make(line, "") : null;
    }
}
