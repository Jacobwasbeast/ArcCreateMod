using ArcCreate.Rendering.Schematics;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Schematics;

internal sealed class ToolScene : PanelScene
{
    private const float HintHeight = 16.0f;

    private static readonly int s_exactRow = SchematicTools.All.Length;

    internal ToolScene(int pad, UILayer layer) : base(pad, layer)
    {
        LocalPlayer player = Minecraft.GetInstance().LocalPlayers[pad];
        BlueprintSession session = BlueprintControls.Of(player);
        for (int i = 0; i < SchematicTools.All.Length; i++)
        {
            SchematicTool tool = SchematicTools.All[i];
            List.AddButton(i, tool.Title);
            List.SetEnabled(i, session.CanUse(tool, player));
            if (session.Tool == tool)
                List.SetFocusId(i);
        }

        List.AddButton(s_exactRow, L10N.GetString("arccreate.schematic.exact"));
    }

    protected override string Title => L10N.GetString("arccreate.schematic.tools");

    protected override float HeaderHeight => HintHeight;

    public override int GetSceneType() => SchematicScreens.ToolsId;

    public override void OnListPress(int id)
    {
        LocalPlayer player = Minecraft.GetInstance().LocalPlayers[PlayerId];
        NavigateBack();
        if (player == null)
            return;
        if (id == s_exactRow)
            SchematicScreens.OpenPlacement(PlayerId);
        else if (BlueprintControls.Of(player).CanUse(SchematicTools.All[id], player))
            BlueprintControls.Of(player).Tool = SchematicTools.All[id];
    }

    protected override void DrawHeader(MenuPainter painter, float x, float y, float width)
    {
        int focus = List.FocusId();
        string text = focus >= 0 && focus < s_exactRow
            ? SchematicTools.All[focus].Description
            : L10N.GetString("arccreate.schematic.exact.description");
        painter.Text(text, (int)x, (int)y, MenuLegacyArt.DefaultLabel, false);
    }
}
