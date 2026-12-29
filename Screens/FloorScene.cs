using System;
using Arc.Api.Client.Networking;
using Arc.Api.Client.Screen;
using ArcCreate.Contraptions.Elevators;
using ArcCreate.Decoration.Doors;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens;

internal sealed class FloorScene : PanelScene
{
    private const int ShortNameRow = 0;
    private const int LongNameRow = 1;
    private const int DoorsRow = 2;
    private const int FacingRow = 3;
    private const int ShortNameLabel = 4;
    private const int LongNameLabel = 5;
    private const string ShortNameKey = "create.elevator_contact.floor_identifier";
    private const string LongNameKey = "create.elevator_contact.floor_description";
    private const string DoorsKey = "create.contraption.door_control";

    private static readonly string[] s_doorNames = { "all", "north", "east", "south", "west", "none" };

    private readonly BlockPos _pos;
    private string _shortName;
    private string _longName;
    private DoorControl _doors;
    private bool _isChanged;

    internal FloorScene(int pad, UILayer layer, FloorRequest request) : base(pad, layer)
    {
        _pos = request.Pos;
        _shortName = request.ShortName;
        _longName = request.LongName;
        _doors = request.Doors;
        List.AddLabel(ShortNameLabel, L10N.GetString(ShortNameKey));
        List.AddTextInput(ShortNameRow, "", _shortName);
        List.AddLabel(LongNameLabel, L10N.GetString(LongNameKey));
        List.AddTextInput(LongNameRow, "", _longName);
        List.AddSlider(DoorsRow, "", 0, DoorControls.Count - 1, (int)_doors, true);
        List.AddLabel(FacingRow, "");
        ShowDoors();
        ShowFacing();
    }

    protected override string Title => L10N.GetString("create.elevator_contact.title");

    public override int GetSceneType() => CreateScreens.FloorId;

    public override void OnListPress(int id)
    {
        if (id == ShortNameRow)
            TextPrompt.Open(this, ShortNameKey, _shortName, Floor.LongestShortName, text => TakeName(id, text));
        else if (id == LongNameRow)
            TextPrompt.Open(this, LongNameKey, _longName, Floor.LongestLongName, text => TakeName(id, text));
    }

    public override void OnListSlide(int id, int value)
    {
        _doors = DoorControls.FromIndex(value);
        _isChanged = true;
        ShowDoors();
    }

    public override void Destroy()
    {
        LocalPlayer player = Minecraft.GetInstance().LocalPlayers[PlayerId];
        if (_isChanged && player?.PacketListener != null)
            player.PacketListener.Send(ClientPlayNetworking.CreateC2SPacket(ElevatorPackets.Contact,
                ElevatorPackets.WriteContact(_pos, _shortName, _longName, _doors)));
        base.Destroy();
    }

    private static string GetDoorName(DoorControl doors) => L10N.GetString(DoorsKey + "." + s_doorNames[(int)doors]);

    private void ShowDoors()
    {
        List.SetCurrent(DoorsRow, (int)_doors);
        List.SetLabel(DoorsRow, L10N.GetString("arccreate.elevator.doors")
            .Replace("%1$s", GetDoorName(_doors), StringComparison.Ordinal));
    }

    private void ShowFacing()
    {
        Direction facing = Minecraft.GetInstance().LocalPlayers[PlayerId]?.GetDirection();
        if (facing == null)
            return;
        string side = facing == Direction.North ? "north" : facing == Direction.East ? "east" :
            facing == Direction.South ? "south" : "west";
        List.SetLabel(FacingRow, L10N.GetString(DoorsKey + ".player_facing")
            .Replace("%1$s", L10N.GetString(DoorsKey + "." + side + ".short"), StringComparison.Ordinal));
    }

    private void TakeName(int row, string text)
    {
        if (row == ShortNameRow)
            _shortName = text;
        else
            _longName = text;
        _isChanged = true;
        List.SetText(row, text);
    }
}
