using System.Collections.Generic;
using Arc.Api.Client.Networking;
using ArcCreate.Contraptions.Elevators;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens;

internal sealed class FloorChoiceScene : PanelScene
{
    private const string UnreachableKey = "create.contraption.controls.floor_unreachable";
    private const string NoFloorsKey = "arccreate.elevator.no_floors";

    private readonly FloorChoiceRequest _request;
    private IReadOnlyList<Floor> _floors;

    internal FloorChoiceScene(int pad, UILayer layer, FloorChoiceRequest request) : base(pad, layer)
    {
        _request = request;
        ListFloors();
        for (int i = 0; i < _floors.Count; i++)
            if (_floors[i].Y == request.Cabin.ShownTarget)
                List.SetFocusId(i);
    }

    protected override string Title => L10N.GetString("arccreate.elevator.choose_floor");

    public override int GetSceneType() => CreateScreens.FloorChoiceId;

    public override void Tick()
    {
        base.Tick();
        if (_request.Entity.Removed)
        {
            NavigateBack();
            return;
        }

        if (_floors == _request.Cabin.Floors)
            return;
        int focus = List.FocusId();
        ListFloors();
        List.SetFocusId(focus);
    }

    public override void OnListPress(int id)
    {
        if (id >= _floors.Count)
            return;
        LocalPlayer player = Minecraft.GetInstance().LocalPlayers[PlayerId];
        if (player?.PacketListener != null && _floors[id].Y != _request.Cabin.ShownTarget)
            ClientPlayNetworking.Send(player.PacketListener, ElevatorPackets.Target,
                ElevatorPackets.WriteTarget(_request.Entity, _floors[id].Y));
        NavigateBack();
    }

    private void ListFloors()
    {
        _floors = _request.Cabin.Floors;
        List.Clear();
        for (int i = _floors.Count - 1; i >= 0; i--)
        {
            Floor floor = _floors[i];
            bool isReachable = _request.Cabin.Reaches(floor.Y);
            string detail = isReachable ? floor.LongName : L10N.GetString(UnreachableKey);
            List.AddButton(i, detail.Length == 0 ? floor.ShortName : floor.ShortName + " - " + detail);
            List.SetEnabled(i, isReachable);
        }

        if (_floors.Count == 0)
            List.AddLabel(0, L10N.GetString(NoFloorsKey));
    }
}
