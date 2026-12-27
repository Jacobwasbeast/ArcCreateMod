using System;
using Arc.Api.Client.Networking;
using ArcCreate.Settings;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens;

internal sealed class NumberScene : PanelScene
{
    private const int ValueRow = 0;
    private const int DirectionRow = 1;
    private const int GroupRow = 2;
    private const int UnitRow = 3;

    private readonly NumberRequest _request;
    private readonly int _start;
    private int _size;
    private int _unit;
    private bool _isNegative;
    private bool _isForGroup;

    internal NumberScene(int pad, UILayer layer, NumberRequest request) : base(pad, layer)
    {
        _request = request;
        _size = request.Range.Sides != null ? Math.Abs(request.Value) : request.Value;
        _isNegative = request.Range.Sides != null && request.Value < 0;
        if (request.Range.Units is { } units)
        {
            _unit = request.Range.FindUnit(request.Value);
            _size = request.Value / units[_unit].Size;
            List.AddSlider(ValueRow, SizeLabel, 1, request.Range.StepsPerUnit, _size, true);
            List.AddButton(UnitRow, UnitLabel);
        }
        else
            List.AddSlider(ValueRow, SizeLabel, request.Range.Lowest, request.Range.Highest, _size, true);
        if (request.Range.Sides != null)
            List.AddButton(DirectionRow, DirectionLabel);
        if (request.HasGroup)
            List.AddButton(GroupRow, GroupLabel);
        _start = Value;
    }

    protected override string Title => L10N.GetString(_request.Range.NameKey);

    private NumberUnit Unit => _request.Range.Units?[_unit];

    private int Value => Unit is { } unit
        ? Math.Max(_request.Range.Lowest, _size * unit.Size)
        : _isNegative
            ? -_size
            : _size;

    private string SizeLabel => _request.Range.Options is { } options
        ? L10N.GetString(options[_size].NameKey)
        : _request.Range.Word is { } word && word.Value == Value
            ? L10N.GetString(word.NameKey)
            : Math.Abs(Value) / (Unit?.Size ?? 1) + " " + L10N.GetString(Unit?.NameKey ?? _request.Range.UnitKey);

    private string UnitLabel => L10N.GetString("arccreate.number.unit") + " " + L10N.GetString(Unit.NameKey);

    private string DirectionLabel =>
        L10N.GetString(_isNegative ? _request.Range.Sides.NegativeKey : _request.Range.Sides.PositiveKey);

    private string GroupLabel =>
        L10N.GetString(_isForGroup ? "arccreate.number.connected_blocks" : "arccreate.number.this_block");

    public override int GetSceneType() => CreateScreens.NumberId;

    public override void OnListSlide(int id, int value)
    {
        _size = value;
        List.SetLabel(ValueRow, SizeLabel);
    }

    public override void OnListPress(int id)
    {
        if (id == DirectionRow)
        {
            _isNegative = !_isNegative;
            List.SetLabel(DirectionRow, DirectionLabel);
            List.SetLabel(ValueRow, SizeLabel);
        }

        if (id == UnitRow)
        {
            _unit = (_unit + 1) % _request.Range.Units.Length;
            List.SetLabel(UnitRow, UnitLabel);
            List.SetLabel(ValueRow, SizeLabel);
        }

        if (id == GroupRow)
        {
            _isForGroup = !_isForGroup;
            List.SetLabel(GroupRow, GroupLabel);
        }
    }

    public override void Destroy()
    {
        LocalPlayer player = Minecraft.GetInstance().LocalPlayers[PlayerId];
        if ((Value != _start || _isForGroup) && player?.PacketListener != null)
            player.PacketListener.Send(ClientPlayNetworking.CreateC2SPacket(BlockNumbers.Channel,
                BlockNumbers.Write(_request.Pos, Value, _isForGroup)));
        base.Destroy();
    }
}
