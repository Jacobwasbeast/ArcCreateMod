using System;
using Arc.Api.Client.Networking;
using ArcCreate.Equipment.Worldshaping;
using ArcCreate.Equipment.Worldshaping.Brushes;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Hud;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens;

internal sealed class WorldshaperScene : PanelScene
{
    private const string KeyPrefix = "create.gui.terrainzapper.";
    private const int BrushRow = 0;
    private const int SizeRow = 1;
    private const int DiagonalRow = 4;
    private const int BorderRow = 5;
    private const int ToolRow = 6;
    private const int PlacementRow = 7;
    private const int PatternRow = 8;
    private const int LongestList = 7;
    private const int Sizes = 3;
    private const float IconBox = 20.0f;
    private const float IconInset = 2.0f;
    private const float TextX = IconBox + 5.0f;
    private const float TextY = 6.0f;
    private const float HeaderGap = 5.0f;

    private static readonly HudPainter s_items = new();

    private readonly WorldshaperRequest _request;
    private readonly int[] _sizes;
    private bool _followsDiagonals;
    private bool _ignoresBorders;
    private Brush _brush;
    private ShaperTool _tool;
    private ShaperPlacement _placement;
    private ShaperPattern _pattern;

    internal WorldshaperScene(int pad, UILayer layer, WorldshaperRequest request) : base(pad, layer)
    {
        _request = request;
        ShaperSettings settings = request.Settings;
        _brush = settings.Brush;
        _tool = settings.Tool;
        _placement = settings.Placement;
        _pattern = settings.Pattern;
        _sizes = new[] { settings.Size.X, settings.Size.Y, settings.Size.Z };
        _followsDiagonals = settings.Size.Y == 0;
        _ignoresBorders = settings.Size.Z == 0;
        List.AddSlider(BrushRow, BrushLabel, 0, Brush.All.Length - 1, Array.IndexOf(Brush.All, _brush), false);
        AddDetails();
    }

    protected override string Title => _request.Title;

    protected override float ListHeight => List.Step(MenuLegacyListKind.Slider) * LongestList;

    protected override float HeaderHeight => IconBox + HeaderGap;

    private string BrushLabel => Describe("brush", _brush.NameKey);
    private string ToolLabel => Describe("tool", _tool.NameKey);
    private string PlacementLabel => Describe("placement", _placement.NameKey);
    private string PatternLabel => Describe("patternSection", _pattern.NameKey);

    public override int GetSceneType() => CreateScreens.WorldshaperId;

    public override void OnListToggle(int id, bool isChecked)
    {
        if (id == DiagonalRow)
            _followsDiagonals = isChecked;
        else
            _ignoresBorders = isChecked;
    }

    public override void OnListSlide(int id, int value)
    {
        switch (id)
        {
            case BrushRow:
                ChangeBrush(Brush.All[value]);
                break;
            case ToolRow:
                _tool = _brush.Tools[value];
                List.SetLabel(ToolRow, ToolLabel);
                break;
            case PlacementRow:
                _placement = ShaperPlacement.All[value];
                List.SetLabel(PlacementRow, PlacementLabel);
                break;
            case PatternRow:
                _pattern = ShaperPattern.All[value];
                List.SetLabel(PatternRow, PatternLabel);
                break;
            default:
                _sizes[id - SizeRow] = value;
                List.SetLabel(id, GetSizeLabel(id - SizeRow));
                break;
        }
    }

    public override void Destroy()
    {
        LocalPlayer player = Minecraft.GetInstance().LocalPlayers[PlayerId];
        if (player?.PacketListener != null)
            player.PacketListener.Send(ClientPlayNetworking.CreateC2SPacket(ShaperChannel.Settings,
                ShaperChannel.Write(_request.Hand, Collect())));
        base.Destroy();
    }

    protected override void DrawHeader(MenuPainter painter, float x, float y, float width)
    {
        MenuLegacyArt.Slot(painter, x, y, IconBox, false, 1.0f);
        bool hasMaterial = !_request.Material.IsEmpty();
        if (hasMaterial)
        {
            s_items.BeginItems();
            s_items.DrawItem(_request.Material, x + IconInset, y + IconInset, 1.0f, false);
            s_items.EndItems();
        }

        string text = hasMaterial
            ? L10N.GetString("create.terrainzapper.usingBlock")
                .Replace("%1$s", _request.Material.GetHoverName(), StringComparison.Ordinal)
            : L10N.GetString("arccreate.worldshaper.no_material");
        painter.Text(painter.Trim(text, (int)(width - TextX)), (int)(x + TextX), (int)(y + TextY),
            MenuLegacyArt.DefaultLabel, false);
    }

    private static string Describe(string title, string choiceKey)
    {
        return L10N.GetString(KeyPrefix + title) + ": " + L10N.GetString(choiceKey);
    }

    private string GetSizeLabel(int index) => L10N.GetString(_brush.GetSizeKey(index)) + ": " + _sizes[index];

    private ShaperSettings Collect()
    {
        BlockPos size = _brush.DependsOnWorld
            ? new BlockPos(_sizes[0], _followsDiagonals ? 0 : 1, _ignoresBorders ? 0 : 1)
            : new BlockPos(_sizes[0], _sizes[1], _sizes[2]);
        return new ShaperSettings(_brush, size, _tool, _placement, _pattern);
    }

    private void ChangeBrush(Brush brush)
    {
        if (brush == _brush)
            return;
        _brush = brush;
        List.SetLabel(BrushRow, BrushLabel);
        List.Items.RemoveRange(SizeRow, List.Items.Count - SizeRow);
        AddDetails();
    }

    private void AddDetails()
    {
        for (int i = 0; i < Sizes && i < _brush.SizeCount; i++)
        {
            _sizes[i] = Math.Clamp(_sizes[i], _brush.GetSmallest(i), _brush.GetLargest(i));
            List.AddSlider(SizeRow + i, GetSizeLabel(i), _brush.GetSmallest(i), _brush.GetLargest(i), _sizes[i], true);
        }

        if (_brush.DependsOnWorld)
        {
            List.AddCheckbox(DiagonalRow, L10N.GetString(KeyPrefix + "searchDiagonal"), _followsDiagonals);
            List.AddCheckbox(BorderRow, L10N.GetString(KeyPrefix + "searchFuzzy"), _ignoresBorders);
        }

        if (Array.IndexOf(_brush.Tools, _tool) < 0)
            _tool = _brush.Tools[0];
        List.AddSlider(ToolRow, ToolLabel, 0, _brush.Tools.Length - 1, Array.IndexOf(_brush.Tools, _tool), false);
        if (!_brush.DependsOnWorld)
            List.AddSlider(PlacementRow, PlacementLabel, 0, ShaperPlacement.All.Length - 1,
                Array.IndexOf(ShaperPlacement.All, _placement), false);
        List.AddSlider(PatternRow, PatternLabel, 0, ShaperPattern.All.Length - 1,
            Array.IndexOf(ShaperPattern.All, _pattern), false);
    }
}
