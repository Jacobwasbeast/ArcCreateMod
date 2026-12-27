using System;
using System.Globalization;
using Arc.Api.Client.Networking;
using ArcCreate.Redstone.Detectors;
using ConsolesForever.Blocks;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Hud;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens;

internal sealed class ThresholdScene : PanelScene
{
    private const int UpperRow = 0;
    private const int LowerRow = 1;
    private const int MeasureRow = 2;
    private const int InvertRow = 3;
    private const int SliderRows = 2;
    private const int StackSize = 64;
    private const int BucketSize = 1000;
    private const int FastRepeats = 7;
    private const int FastParts = 100;
    private const float IconBox = 20.0f;
    private const float IconInset = 2.0f;
    private const float LineHeight = 10.0f;
    private const float TextX = IconBox + 5.0f;

    private static readonly HudPainter s_items = new();

    private readonly ThresholdRequest _request;
    private readonly StepButtons _steps;
    private readonly ThresholdSettings _start;
    private ThresholdSettings _settings;
    private ThresholdKind _kind;
    private int _lowest;
    private int _highest;
    private Block _block;
    private ItemInstance _icon = ItemInstance.Empty;

    internal ThresholdScene(int pad, UILayer layer, ThresholdRequest request) : base(pad, layer)
    {
        _request = request;
        _steps = new StepButtons(List, SliderRows);
        ThresholdSwitchBlockEntity threshold = FindSwitch();
        _start = _settings = threshold?.Settings ?? default;
        Arrange(threshold);
    }

    protected override string Title => L10N.GetString("create.gui.threshold_switch.title");

    protected override float HeaderHeight => IconBox + 5.0f;

    protected override float SideRoom => StepButtons.Room;

    private int StepSize => _kind switch
    {
        ThresholdKind.Fluids => BucketSize,
        ThresholdKind.Items when _settings.InStacks => StackSize,
        _ => 1
    };

    private string UnitKey => _kind == ThresholdKind.Fluids ? "create.schedule.condition.threshold.buckets" :
        _settings.InStacks ? "create.schedule.condition.threshold.stacks" : "create.schedule.condition.threshold.items";

    public override int GetSceneType() => CreateScreens.ThresholdId;

    public override void Tick()
    {
        base.Tick();
        ThresholdSwitchBlockEntity threshold = FindSwitch();
        if ((threshold?.Kind ?? ThresholdKind.Unsupported) != _kind ||
            threshold != null && (threshold.Lowest != _lowest || threshold.Highest != _highest))
            Arrange(threshold);
    }

    public override void OnListSlide(int id, int value)
    {
        int step = StepSize;
        if (id == UpperRow)
        {
            int lower = _settings.OffBelow / step;
            _settings = _settings with
            {
                OnAbove = value * step, OffBelow = (lower >= value && value > 0 ? value - 1 : lower) * step
            };
        }
        else
        {
            int upper = _settings.OnAbove / step;
            _settings = _settings with { OnAbove = Math.Max(upper, value + 1) * step, OffBelow = value * step };
        }

        ShowValues();
    }

    public override void OnListPress(int id)
    {
        if (id == MeasureRow)
        {
            _settings = _settings with { InStacks = !_settings.InStacks };
            Arrange(FindSwitch());
        }

        if (id == InvertRow)
        {
            _settings = _settings with { IsInverted = !_settings.IsInverted };
            ShowValues();
        }
    }

    public override bool HandleAction(int action, bool repeat, bool pressed, ref bool handled)
    {
        if (repeat && List.SliderFocused() && List.Repeats >= FastRepeats &&
            action is (int)ControllerActionId.MenuLeft or (int)ControllerActionId.MenuRight)
        {
            MenuLegacyListItem item = List.Focused();
            int step = (item.Maximum - item.Minimum) / FastParts;
            MoveSlider(item, action == (int)ControllerActionId.MenuLeft ? -step : step);
        }

        return false;
    }

    public override bool PointerOnControl(float x, float y)
    {
        return _steps.Find(x, y, out _, out _) || base.PointerOnControl(x, y);
    }

    public override void PointerMoved(float x, float y)
    {
        _steps.MoveTo(x, y);
        base.PointerMoved(x, y);
    }

    public override void PointerPressed(float x, float y)
    {
        if (_steps.Press(x, y, out int row, out int step))
            MoveSlider(List.Items[row], step);
        else
            base.PointerPressed(x, y);
    }

    public override void PointerHeld(float x, float y)
    {
        if (_steps.Hold(x, y, out int row, out int step))
            MoveSlider(List.Items[row], step);
        else
            base.PointerHeld(x, y);
    }

    public override void Draw(MenuPainter painter)
    {
        base.Draw(painter);
        _steps.Draw(painter);
    }

    public override void Destroy()
    {
        LocalPlayer player = Minecraft.GetInstance().LocalPlayers[PlayerId];
        if (_settings != _start && player?.PacketListener != null)
            player.PacketListener.Send(ClientPlayNetworking.CreateC2SPacket(ThresholdChannel.Id,
                ThresholdChannel.Write(_request.Pos, _settings)));
        base.Destroy();
    }

    protected override void DrawHeader(MenuPainter painter, float x, float y, float width)
    {
        ThresholdSwitchBlockEntity threshold = FindSwitch();
        FindIcon(threshold);
        MenuLegacyArt.Slot(painter, x, y, IconBox, false, 1.0f);
        if (!_icon.IsEmpty())
        {
            s_items.BeginItems();
            s_items.DrawItem(_icon, x + IconInset, y + IconInset, 1.0f, false);
            s_items.EndItems();
        }

        string name = _icon.IsEmpty()
            ? L10N.GetString("create.gui.threshold_switch.not_attached")
            : _icon.GetHoverName();
        int room = (int)(width - TextX);
        painter.Text(painter.Trim(name, room), (int)(x + TextX), (int)y + 1, MenuLegacyArt.DefaultLabel, false);
        if (!_icon.IsEmpty())
            painter.Text(painter.Trim(DescribeAmount(threshold), room), (int)(x + TextX), (int)(y + LineHeight) + 1,
                MenuLegacyArt.DefaultLabel, false);
    }

    private static string Fill(string key, string first, string second = "")
    {
        return L10N.GetString(key).Replace("%1$s", first, StringComparison.Ordinal)
            .Replace("%2$s", second, StringComparison.Ordinal);
    }

    private ThresholdSwitchBlockEntity FindSwitch()
    {
        return Minecraft.GetInstance().LocalPlayers[PlayerId]?.Level?.GetBlockEntity(_request.Pos) as
            ThresholdSwitchBlockEntity;
    }

    private void FindIcon(ThresholdSwitchBlockEntity threshold)
    {
        Block block = threshold?.Level.GetBlockState(threshold.Target).GetBlock();
        if (block == _block)
            return;
        _block = block;
        _icon = block == null ? ItemInstance.Empty : new ItemInstance(block);
    }

    private void Arrange(ThresholdSwitchBlockEntity threshold)
    {
        _kind = threshold?.Kind ?? ThresholdKind.Unsupported;
        _lowest = threshold?.Lowest ?? 0;
        _highest = threshold?.Highest ?? 0;
        int step = StepSize;
        int lowest = _lowest / step;
        int highest = Math.Max(_highest / step, lowest + 1);
        bool isUsable = _kind != ThresholdKind.Unsupported;
        if (isUsable)
        {
            int upper = Math.Clamp(_settings.OnAbove / step, lowest + 1, highest);
            int lower = Math.Clamp(_settings.OffBelow / step, lowest, highest - 1);
            _settings = _settings with { OnAbove = upper * step, OffBelow = Math.Min(lower, upper - 1) * step };
        }

        int focus = List.FocusId();
        List.Clear();
        List.AddSlider(UpperRow, "", lowest + 1, highest, _settings.OnAbove / step, true);
        List.AddSlider(LowerRow, "", lowest, highest - 1, _settings.OffBelow / step, true);
        List.SetEnabled(UpperRow, isUsable);
        List.SetEnabled(LowerRow, isUsable);
        if (_kind == ThresholdKind.Items)
            List.AddButton(MeasureRow, "");
        List.AddButton(InvertRow, "");
        if (List.Find(focus) != null)
            List.SetFocusId(focus);
        ShowValues();
    }

    private void MoveSlider(MenuLegacyListItem item, int step)
    {
        int value = Math.Clamp(item.Current + step, item.Minimum, item.Maximum);
        if (value == item.Current)
            return;
        OnListSlide(item.Id, value);
    }

    private void ShowValues()
    {
        int step = StepSize;
        bool isInverted = _settings.IsInverted;
        List.SetCurrent(UpperRow, _settings.OnAbove / step);
        List.SetCurrent(LowerRow, _settings.OffBelow / step);
        List.SetLabel(UpperRow, Fill(isInverted ? "arccreate.threshold.off_above" : "arccreate.threshold.on_above",
            DescribeValue(_settings.OnAbove)));
        List.SetLabel(LowerRow, Fill(isInverted ? "arccreate.threshold.on_below" : "arccreate.threshold.off_below",
            DescribeValue(_settings.OffBelow)));
        if (List.Find(MeasureRow) != null)
            List.SetLabel(MeasureRow, Fill("arccreate.threshold.measure", L10N.GetString(UnitKey)));
        List.SetLabel(InvertRow,
            L10N.GetString(isInverted ? "arccreate.threshold.inverted" : "arccreate.threshold.not_inverted"));
    }

    private string DescribeValue(int value)
    {
        string number = (value / StepSize).ToString(CultureInfo.InvariantCulture);
        if (_kind == ThresholdKind.Measured && FindSwitch()?.MeasureKey is { } key)
            return Fill(key, number);
        return _kind == ThresholdKind.Unsupported ? number : number + " " + L10N.GetString(UnitKey);
    }

    private string DescribeAmount(ThresholdSwitchBlockEntity threshold)
    {
        if (_kind == ThresholdKind.Unsupported || threshold == null)
            return L10N.GetString("create.gui.threshold_switch.incompatible");
        string highest = DescribeValue(_highest);
        return Fill("create.gui.threshold_switch.currently", DescribeValue(threshold.Amount)) + " " +
               (_lowest / StepSize == 0
                   ? Fill("create.gui.threshold_switch.range_max", highest)
                   : Fill("create.gui.threshold_switch.range", DescribeValue(_lowest), highest));
    }
}
