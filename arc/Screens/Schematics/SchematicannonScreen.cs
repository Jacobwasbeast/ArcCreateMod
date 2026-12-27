using System.Collections.Generic;
using ArcCreate.Schematics.Cannon;
using ArcCreate.Screens.Filters;
using ArcCreate.Settings.Server;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Entities.Players;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Schematics;

public sealed class SchematicannonScreen : StationScreen<SchematicannonMenu>
{
    private const string OptionPrefix = "create.gui.schematicannon.option.";
    private const string SlotPrefix = "create.gui.schematicannon.slot.";
    private const string OwnPrefix = "arccreate.cannon.";
    private const SceneSection Start = FirstButton + (int)CannonButton.Start;
    private const SceneSection Pause = FirstButton + (int)CannonButton.Pause;
    private const SceneSection Stop = FirstButton + (int)CannonButton.Stop;
    private const SceneSection Mode = FirstButton + (int)CannonButton.Mode;
    private const SceneSection SkipMissing = FirstButton + (int)CannonButton.SkipMissing;
    private const SceneSection KeepBlockEntities = FirstButton + (int)CannonButton.KeepBlockEntities;
    private const float RowGap = 10.0f;
    private const float BarHeight = 40.0f;
    private const float LabelDrop = BarHeight + RowGap;
    private const float SlotDrop = LabelDrop + 26.0f;
    private const float ControlDrop = SlotDrop + StageSlot + RowGap;
    private const float OptionDrop = ControlDrop + ButtonHeight + RowGap;
    private const float OptionPitch = ButtonHeight + ButtonGap;
    private const float SlotGap = 8.0f;
    private const float PaperX = ListX + 124.0f;
    private const float FuelX = ListX + 248.0f;
    private const float ThirdWidth = (ListRight - ListX - 2.0f * ButtonGap) / 3.0f;
    private const float IconSize = 32.0f;
    private const float IconInset = 4.0f;
    private const int Percent = 100;

    internal SchematicannonScreen(SchematicannonMenu handler, Inventory inventory, string title) : base(handler,
        inventory, title)
    {
        Open();
    }

    protected override float BodyHeight => OptionDrop + 2.0f * OptionPitch + ButtonHeight;
    protected override SceneSection EndSection => KeepBlockEntities + 1;

    private SchematicannonBlockEntity Cannon => handler.Cannon;
    private bool HasJob => Cannon.State != CannonState.Stopped;

    protected override void LayoutBody()
    {
        float top = BodyY + SlotDrop;
        StageStationSlot(SchematicannonBlockEntity.SchematicSlot, ListX, top);
        StageStationSlot(SchematicannonBlockEntity.OutputSlot, ListX + StageSlot + SlotGap, top);
        StageStationSlot(SchematicannonBlockEntity.PaperSlot, PaperX, top);
        StageStationSlot(SchematicannonBlockEntity.ListSlot, PaperX + StageSlot + SlotGap, top);
        StageStationSlot(SchematicannonBlockEntity.FuelSlot, FuelX, top);
        for (int i = 0; i < 3; i++)
        {
            float x = ListX + i * (ThirdWidth + ButtonGap);
            StageButton(Start + i, x, BodyY + ControlDrop, x + ThirdWidth, BodyY + ControlDrop + ButtonHeight);
            float y = BodyY + OptionDrop + i * OptionPitch;
            StageButton(Mode + i, ListX, y, ListRight, y + ButtonHeight);
        }
    }

    protected override void DrawBody(MenuPainter painter)
    {
        DrawStatus(painter);
        StageLabel(painter, L10N.GetString(OwnPrefix + "schematic"), ListX, BodyY + LabelDrop, PaperX, false);
        StageLabel(painter, L10N.GetString(OwnPrefix + "checklist"), PaperX, BodyY + LabelDrop, FuelX, false);
        StageLabel(painter, L10N.GetString(OwnPrefix + "fuel"), FuelX, BodyY + LabelDrop, ListRight, false);
        for (int slot = 0; slot < OwnSlots; slot++)
            DrawSection(painter, FirstSlot + slot);
        DrawFuel(painter);
        DrawButton(painter, Start, L10N.GetString(OwnPrefix + "start"), IsChoice(Start));
        DrawButton(painter, Pause, L10N.GetString(OwnPrefix + "pause"), IsChoice(Pause));
        DrawButton(painter, Stop, L10N.GetString(OwnPrefix + "stop"), IsChoice(Stop));
        for (SceneSection option = Mode; option <= KeepBlockEntities; option++)
            DrawButton(painter, option, GetOptionText(option), true);
    }

    protected override void PressButton(SceneSection section)
    {
        if (IsChoice(section))
            Press(section - FirstButton);
    }

    protected override bool IsChoice(SceneSection section)
    {
        return section switch
        {
            Start => Cannon.State == CannonState.Paused && !IsWaiting,
            Pause => Cannon.State == CannonState.Running || IsWaiting,
            Stop => HasJob && (Cannon.State == CannonState.Running || Cannon.Status != CannonStatus.Ready),
            _ => section is Mode or SkipMissing or KeepBlockEntities
        };
    }

    private bool IsWaiting => Cannon.Status is CannonStatus.Missing or CannonStatus.NoFuel or CannonStatus.NotLoaded;

    public override List<HtmlString> GetSectionHoverText(SceneSection section)
    {
        if (GetOption(section) is { } option)
            return HintText.Make(GetOptionText(section), L10N.GetString(OptionPrefix + option + ".description"));
        string key = (section - FirstSlot) switch
        {
            SchematicannonBlockEntity.SchematicSlot => "schematic",
            SchematicannonBlockEntity.PaperSlot => "listPrinter",
            SchematicannonBlockEntity.FuelSlot => "gunpowder",
            _ => null
        };
        return key != null && GetStationItem(section - FirstSlot).IsEmpty()
            ? HintText.Make("", L10N.GetString(SlotPrefix + key))
            : null;
    }

    private string GetOption(SceneSection section)
    {
        return section switch
        {
            Mode => Cannon.Options.Mode switch
            {
                ReplaceMode.KeepSolid => "dontReplaceSolid",
                ReplaceMode.SolidBySolid => "replaceWithSolid",
                ReplaceMode.SolidByAny => "replaceWithAny",
                _ => "replaceWithEmpty"
            },
            SkipMissing => "skipMissing",
            KeepBlockEntities => "skipBlockEntities",
            _ => null
        };
    }

    private string GetOptionText(SceneSection section)
    {
        string text = L10N.GetString(OptionPrefix + GetOption(section));
        if (section == Mode)
            return text;
        bool isOn = section == SkipMissing ? Cannon.Options.SkipsMissing : !Cannon.Options.ReplacesBlockEntities;
        return text + ": " + L10N.GetString(OwnPrefix + (isOn ? "on" : "off"));
    }

    private void DrawStatus(MenuPainter painter)
    {
        string text = L10N.GetString("create.schematicannon.status." + Cannon.Status);
        if (!Cannon.Missing.IsEmpty())
            text += " " + Cannon.Missing.GetHoverName();
        else if (Cannon.State == CannonState.Running)
            text += " " + (int)(Cannon.Progress * Percent) + "%";
        DrawBar(painter, ListX, BodyY, ListRight, BodyY + BarHeight, Cannon.Progress, text);
        if (!Cannon.Missing.IsEmpty())
            StageItem(Cannon.Missing, ListRight - IconSize - IconInset, BodyY + IconInset, IconSize, 1.0f);
    }

    private void DrawFuel(MenuPainter painter)
    {
        float top = BodyY + SlotDrop;
        DrawBar(painter, FuelX + StageSlot + SlotGap, top, ListRight, top + StageSlot,
            Cannon.HasCrate ? 1.0f : (float)Cannon.Shots / SchematicSettings.ShotsPerGunpowder.Value,
            Cannon.HasCrate ? L10N.GetString(OwnPrefix + "creative") : Cannon.Shots.ToString());
    }
}
