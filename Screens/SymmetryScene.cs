using System;
using Arc.Api.Client.Networking;
using ArcCreate.Equipment.Symmetry;
using ArcCreate.Rendering.Equipment;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Hud;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens;

internal sealed class SymmetryScene : PanelScene
{
    private const int KindRow = 0;
    private const int OrientationRow = 1;
    private const int RowCount = 2;
    private const float PreviewHeight = 58.0f;
    private const float PreviewGap = 6.0f;
    private const float PreviewScale = 46.0f;
    private const float PreviewDepth = 100.0f;
    private const float PreviewTilt = 25.0f;
    private const float PreviewTurn = -30.0f;

    private static readonly HudPainter s_items = new();

    private readonly SymmetryRequest _request;
    private MirrorKind _kind;
    private int _orientation;

    internal SymmetryScene(int pad, UILayer layer, SymmetryRequest request) : base(pad, layer)
    {
        _request = request;
        _kind = request.Kind;
        _orientation = request.Orientation;
        List.AddSlider(KindRow, KindLabel, 0, MirrorKind.All.Length - 1, Array.IndexOf(MirrorKind.All, _kind), false);
        AddOrientations();
    }

    protected override string Title => _request.Title;

    protected override float ListHeight => List.Step(MenuLegacyListKind.Slider) * RowCount;

    protected override float HeaderHeight => PreviewHeight + PreviewGap;

    private string KindLabel =>
        L10N.GetString("create.gui.symmetryWand.mirrorType") + ": " + L10N.GetString(_kind.NameKey);

    private string OrientationLabel => L10N.GetString("create.gui.symmetryWand.orientation") + ": " +
                                       L10N.GetString(_kind.Alignments[_orientation].NameKey);

    public override int GetSceneType() => CreateScreens.SymmetryId;

    public override void OnListSlide(int id, int value)
    {
        if (id == KindRow)
        {
            if (_kind == MirrorKind.All[value])
                return;
            _kind = MirrorKind.All[value];
            _orientation = 0;
            List.SetLabel(KindRow, KindLabel);
            List.Items.RemoveRange(OrientationRow, List.Items.Count - OrientationRow);
            AddOrientations();
        }
        else
        {
            _orientation = value;
            List.SetLabel(OrientationRow, OrientationLabel);
        }
    }

    public override void Destroy()
    {
        LocalPlayer player = Minecraft.GetInstance().LocalPlayers[PlayerId];
        if (player?.PacketListener != null)
            player.PacketListener.Send(ClientPlayNetworking.CreateC2SPacket(SymmetryChannel.Settings,
                SymmetryChannel.Write(_request.Hand, _kind, _orientation)));
        base.Destroy();
    }

    protected override void DrawHeader(MenuPainter painter, float x, float y, float width)
    {
        MenuLegacyArt.Recess(painter, x, y, x + width, y + PreviewHeight, 1.0f);
        s_items.BeginItems();
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + width / 2.0f, y + PreviewHeight / 2.0f, PreviewDepth);
        GlStateManager.Scalef(PreviewScale, -PreviewScale, PreviewScale);
        GlStateManager.Rotatef(PreviewTilt, 1.0f, 0.0f, 0.0f);
        GlStateManager.Rotatef(PreviewTurn, 0.0f, 1.0f, 0.0f);
        SymmetryMirrors.DrawModel(_kind, _kind.Alignments[_orientation]);
        GlStateManager.PopMatrix();
        s_items.EndItems();
    }

    private void AddOrientations()
    {
        List.AddSlider(OrientationRow, OrientationLabel, 0, _kind.Alignments.Length - 1, _orientation, false);
        List.SetEnabled(OrientationRow, _kind.Alignments.Length > 1);
    }
}
