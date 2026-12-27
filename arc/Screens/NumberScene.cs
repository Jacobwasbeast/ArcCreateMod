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

    private readonly NumberRequest _request;
    private int _size;
    private bool _isNegative;

    internal NumberScene(int pad, UILayer layer, NumberRequest request) : base(pad, layer)
    {
        _request = request;
        _size = request.Range.HasDirection ? Math.Abs(request.Value) : request.Value;
        _isNegative = request.Range.HasDirection && request.Value < 0;
        List.AddSlider(ValueRow, SizeLabel, request.Range.Lowest, request.Range.Highest, _size, true);
        if (request.Range.HasDirection)
            List.AddButton(DirectionRow, DirectionLabel);
    }

    private string SizeLabel => _request.Range.Options is { } options
        ? L10N.GetString(options[_size].NameKey)
        : _size + " " + L10N.GetString(_request.Range.UnitKey);
    protected override string Title => L10N.GetString(_request.Range.NameKey);


    private string DirectionLabel =>
        L10N.GetString(_isNegative ? "create.generic.clockwise" : "create.generic.counter_clockwise");

    public override int GetSceneType() => CreateScreens.NumberId;

    public override void OnListSlide(int id, int value)
    {
        _size = value;
        List.SetLabel(ValueRow, SizeLabel);
    }

    public override void OnListPress(int id)
    {
        if (id != DirectionRow)
            return;
        _isNegative = !_isNegative;
        List.SetLabel(DirectionRow, DirectionLabel);
    }

    public override void Destroy()
    {
        int value = _isNegative ? -_size : _size;
        LocalPlayer player = Minecraft.GetInstance().LocalPlayers[PlayerId];
        if (value != _request.Value && player?.PacketListener != null)
            player.PacketListener.Send(ClientPlayNetworking.CreateC2SPacket(BlockNumbers.Channel,
                BlockNumbers.Write(_request.Pos, value)));
        base.Destroy();
    }
}
