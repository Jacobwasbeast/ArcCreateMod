using Arc.Api.Client.Networking;
using ArcCreate.Sequencing;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens;

internal sealed class SequenceScene : PanelScene
{
    private readonly SequenceRequest _request;

    internal SequenceScene(int pad, UILayer layer, SequenceRequest request) : base(pad, layer)
    {
        _request = request;
        ShowSteps();
    }

    protected override string Title => L10N.GetString("create.gui.sequenced_gearshift.title");

    protected override float ListHeight => List.Step(MenuLegacyListKind.Button) * Sequence.MostSteps;

    public override int GetSceneType() => CreateScreens.SequenceId;

    public override void HandleGainFocus(bool hadFocus)
    {
        base.HandleGainFocus(hadFocus);
        int focus = List.FocusId();
        List.Clear();
        ShowSteps();
        List.SetFocusId(focus);
    }

    public override void OnListPress(int id)
    {
        CreateScreens.OpenStep(PlayerId, new StepRequest(_request.Sequence, id));
    }

    public override void Destroy()
    {
        LocalPlayer player = Minecraft.GetInstance().LocalPlayers[PlayerId];
        if (player?.PacketListener != null)
            player.PacketListener.Send(ClientPlayNetworking.CreateC2SPacket(SequenceChannel.Id,
                SequenceChannel.Write(_request.Pos, _request.Sequence)));
        base.Destroy();
    }

    private void ShowSteps()
    {
        for (int i = 0; i < _request.Sequence.Count; i++)
            List.AddButton(i, i + 1 + ". " + Describe(_request.Sequence.Get(i)));
    }

    private static string Describe(Instruction step)
    {
        string text = L10N.GetString(step.Type.NameKey);
        if (step.Type.ValueKey != null)
            text += ": " + step.Type.Write(step.Value);
        return step.Type.IsTurning ? text + "  " + step.Speed.Mark : text;
    }
}
