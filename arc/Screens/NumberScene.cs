using System;
using Arc.Api.Client.Networking;
using ArcCreate.Settings;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens;

internal sealed class NumberScene : UILegacyScene
{
    private const int ValueRow = 0;
    private const int DirectionRow = 1;
    private const float Inset = 9.0f;
    private const float TitleRoom = 23.0f;
    private const float PanelRoom = 32.0f;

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

    public override void Draw(MenuPainter painter)
    {
        float width = List.Width + Inset * 2.0f;
        float height = List.ContentHeight();
        float x = MathF.Floor((Frame.Width - width) / 2.0f);
        float y = MathF.Floor(CompactTop(height + PanelRoom));
        MenuLegacyArt.Panel(painter, x, y, x + width, y + height + PanelRoom, 1.0f);
        painter.Text(L10N.GetString(_request.Range.NameKey), (int)(x + Inset), (int)(y + Inset),
            MenuLegacyArt.DefaultLabel, false);
        List.Place(x + Inset, y + TitleRoom, height);
        List.Draw(painter, 1.0f);
    }
}
