using System;
using System.Collections.Generic;
using System.Globalization;
using Arc.Api.Client.Networking;
using ArcCreate.Redstone.DisplayLinks;
using ArcCreate.Redstone.DisplayLinks.Sources;
using ArcCreate.Redstone.DisplayLinks.Targets;
using ConsolesForever.Blocks;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Components.Keyboard;
using ConsolesForever.Client.Gui.Hud;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Platform;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens;

internal sealed class DisplayLinkScene : PanelScene
{
    private const string KeyPrefix = "create.display_link.";
    private const int SourceRow = 0;
    private const int LineRow = 1;
    private const int OptionRow = 10;
    private const int LabelRow = 100;
    private const float IconBox = 20.0f;
    private const float IconInset = 2.0f;
    private const float LineHeight = 10.0f;
    private const float TextX = IconBox + 4.0f;
    private const float HalfGap = 3.0f;

    private static readonly HudPainter s_items = new();

    private readonly BlockPos _pos;
    private readonly DisplayLinkBlockEntity _link;
    private readonly CompoundTag _settings;
    private readonly IReadOnlyList<DisplaySource> _sources = Array.Empty<DisplaySource>();
    private readonly DisplayTarget _target;
    private readonly ItemInstance _sourceIcon = ItemInstance.Empty;
    private readonly ItemInstance _targetIcon = ItemInstance.Empty;
    private readonly int _rows = 1;
    private int _source;
    private int _line;
    private int _typedRow = -1;

    internal DisplayLinkScene(int pad, UILayer layer, DisplayLinkRequest request) : base(pad, layer)
    {
        _pos = request.Pos;
        Level level = Minecraft.GetInstance().LocalPlayers[pad].Level;
        _link = level.GetBlockEntity(_pos) as DisplayLinkBlockEntity;
        _settings = _link?.Config.Copy() ?? new CompoundTag();
        if (_link == null)
            return;
        _sources = DisplaySources.At(level, _link.SourcePos);
        _target = DisplayTargets.At(level, _link.TargetPos);
        _sourceIcon = MakeIcon(level, _link.SourcePos);
        _targetIcon = MakeIcon(level, _link.TargetPos);
        _rows = _target?.Measure(level, _link.TargetPos).Rows ?? 1;
        _line = Math.Clamp(_link.TargetLine, 0, _rows - 1);
        for (int i = 0; i < _sources.Count; i++)
            if (_sources[i] == _link.Source)
                _source = i;
        Arrange();
    }

    protected override string Title => L10N.GetString(KeyPrefix + "title");

    protected override float HeaderHeight => IconBox + 5.0f;

    private DisplaySource Source => _sources.Count == 0 ? null : _sources[_source];

    private IReadOnlyList<DisplayOption> Options =>
        Source?.GetOptions(new DisplayContext(_link)) ?? Array.Empty<DisplayOption>();

    public override int GetSceneType() => CreateScreens.DisplayLinkId;

    public override bool InputBlocked() => _typedRow >= 0;

    public override void HandleDestroy() => KeyboardDock.Destroy(GetCallbackUniqueId());

    public override void OnListPress(int id)
    {
        if (id == SourceRow)
        {
            _source = (_source + 1) % _sources.Count;
            Arrange();
        }
        else if (id >= OptionRow && id < LabelRow)
            ChangeOption(id, Options[id - OptionRow]);
    }

    public override void OnListSlide(int id, int value)
    {
        if (id >= OptionRow)
            _settings.PutInt(Options[id - OptionRow].Name, value);
        else
            _line = value;
        ShowValues();
    }

    public override void Destroy()
    {
        LocalPlayer player = Minecraft.GetInstance().LocalPlayers[PlayerId];
        if (_link != null && player?.PacketListener != null)
            player.PacketListener.Send(ClientPlayNetworking.CreateC2SPacket(DisplayLinkChannel.Id,
                DisplayLinkChannel.Write(_pos, Source?.Name ?? "", _settings, _line)));
        base.Destroy();
    }

    protected override void DrawHeader(MenuPainter painter, float x, float y, float width)
    {
        float half = (width - HalfGap) / 2.0f;
        DrawEnd(painter, _sourceIcon, "reading_from", x, y, half);
        DrawEnd(painter, _targetIcon, "writing_to", x + half + HalfGap, y, half);
    }

    private static void DrawEnd(MenuPainter painter, ItemInstance icon, string key, float x, float y, float width)
    {
        MenuLegacyArt.Slot(painter, x, y, IconBox, false, 1.0f);
        if (!icon.IsEmpty())
        {
            s_items.BeginItems();
            s_items.DrawItem(icon, x + IconInset, y + IconInset, 1.0f, false);
            s_items.EndItems();
        }

        int room = (int)(width - TextX);
        int left = (int)(x + TextX);
        painter.Text(painter.Trim(L10N.GetString(KeyPrefix + key), room), left, (int)y + 1,
            MenuLegacyArt.DefaultLabel, false);
        if (!icon.IsEmpty())
            painter.Text(painter.Trim(icon.GetHoverName(), room), left, (int)(y + LineHeight) + 1,
                MenuLegacyArt.DefaultLabel, false);
    }

    private static ItemInstance MakeIcon(Level level, BlockPos pos)
    {
        Block block = level.GetBlockState(pos).GetBlock();
        ItemInstance icon = block.GetCloneItemInstance(level, pos, level.GetBlockState(pos));
        return icon == null || icon.IsEmpty() ? new ItemInstance(block) : icon;
    }

    private static int TextReturned(object context, bool accepted)
    {
        ConsoleUIController.Instance.EnterCallbackIdCriticalSection();
        if (ConsoleUIController.Instance.GetSceneFromCallbackId((uint)context) is DisplayLinkScene scene)
            scene.AcceptText(accepted);
        ConsoleUIController.Instance.LeaveCallbackIdCriticalSection();
        return 0;
    }

    private void AcceptText(bool isAccepted)
    {
        int row = _typedRow;
        _typedRow = -1;
        if (!isAccepted || row < 0)
            return;
        var letters = new char[DisplayOption.LongestText + 1];
        KeyboardDock.GetText(letters, DisplayOption.LongestText);
        int length = Array.IndexOf(letters, '\0');
        string text = new string(letters, 0, length < 0 ? letters.Length : length).Trim();
        _settings.PutString(Options[row - OptionRow].Name, text);
        List.SetText(row, text);
    }

    private void Arrange()
    {
        int focus = List.FocusId();
        List.Clear();
        if (_sources.Count == 0)
            List.AddLabel(LabelRow, L10N.GetString(KeyPrefix + "no_source"));
        else if (_sources.Count == 1)
            List.AddLabel(LabelRow, L10N.GetString(Source.NameKey));
        else
            List.AddButton(SourceRow, L10N.GetString(Source.NameKey));
        Source?.Prepare(new DisplayContext(_link), _settings);
        IReadOnlyList<DisplayOption> options = Options;
        for (int i = 0; i < options.Count; i++)
        {
            if (options[i].IsNumber)
            {
                List.AddSlider(OptionRow + i, "", options[i].Least, options[i].Most, options[i].Read(_settings), true);
            }
            else if (options[i].IsText)
            {
                List.AddLabel(LabelRow + OptionRow + i, L10N.GetString(options[i].TitleKey) + ":");
                List.AddTextInput(OptionRow + i, "", _settings.GetString(options[i].Name));
            }
            else
            {
                List.AddButton(OptionRow + i, "");
            }
        }

        if (_target == null)
            List.AddLabel(LabelRow + 1, L10N.GetString(KeyPrefix + "no_target"));
        else if (_rows > 1)
            List.AddSlider(LineRow, "", 0, _rows - 1, _line, true);
        if (List.Find(focus) != null)
            List.SetFocusId(focus);
        ShowValues();
    }

    private void ShowValues()
    {
        IReadOnlyList<DisplayOption> options = Options;
        for (int i = 0; i < options.Count; i++)
        {
            DisplayOption option = options[i];
            if (option.IsText)
                continue;
            int value = option.Read(_settings);
            string choice = option.IsNumber ? option.Print(value) : L10N.GetString(option.ChoiceKeys[value]);
            List.SetLabel(OptionRow + i,
                option.TitleKey == null ? choice : L10N.GetString(option.TitleKey) + ": " + choice);
        }

        if (List.Find(LineRow) == null)
            return;
        string title = Source is { IsSingleLine: false } ? "display_on_multiline" : "display_on";
        string line = L10N.GetString(_target.LineKey).Replace("%1$s",
            (_line + 1).ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        List.SetCurrent(LineRow, _line);
        List.SetLabel(LineRow, L10N.GetString(KeyPrefix + title) + " " + line);
    }

    private void ChangeOption(int row, DisplayOption option)
    {
        if (!option.IsText)
        {
            _settings.PutInt(option.Name, (option.Read(_settings) + 1) % option.ChoiceKeys.Length);
            ShowValues();
            return;
        }

        _typedRow = row;
        uint busy = KeyboardDock.RequestKeyboard(L10N.GetString(option.TitleKey), _settings.GetString(option.Name),
            (uint)PlayerId, DisplayOption.LongestText, TextReturned, GetCallbackUniqueId(),
            KeyboardMode.KeyboardMode0);
        if (busy != 0)
            _typedRow = -1;
    }
}
