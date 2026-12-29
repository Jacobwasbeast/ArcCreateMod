using Arc.Api.Client.Screen;
using ArcCreate.Rendering.Schematics;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Schematics;

internal sealed class QuillScene : PanelScene
{
    private const int NameRow = 0;
    private const int ConvertRow = 1;
    private const int SaveRow = 2;
    private const int DiscardRow = 3;
    private const int NameLabel = 4;
    private const int LongestTitle = 35;
    private const string TitleKey = "create.schematicAndQuill.title";

    private string _title = L10N.GetString("create.schematicAndQuill.fallbackName");

    internal QuillScene(int pad, UILayer layer) : base(pad, layer)
    {
        List.AddLabel(NameLabel, L10N.GetString(TitleKey));
        List.AddTextInput(NameRow, "", _title);
        List.AddButton(ConvertRow, L10N.GetString("arccreate.schematic.save_and_use"));
        List.AddButton(SaveRow, L10N.GetString("arccreate.schematic.save"));
        List.AddButton(DiscardRow, L10N.GetString("arccreate.schematic.discard"));
        List.SetFocusId(NameRow);
    }

    protected override string Title => L10N.GetString("item.create.schematic_and_quill");

    public override int GetSceneType() => SchematicScreens.PromptId;

    public override void OnListPress(int id)
    {
        if (id == NameRow)
        {
            TextPrompt.Open(this, TitleKey, _title, LongestTitle, TakeTitle);
            return;
        }

        if (Minecraft.GetInstance().LocalPlayers[PlayerId] is { } player)
            Act(player, id);
        NavigateBack();
    }

    private void TakeTitle(string text)
    {
        if (text.Length == 0)
            return;
        _title = text;
        List.SetText(NameRow, text);
    }

    private void Act(LocalPlayer player, int row)
    {
        QuillSession session = QuillControls.Of(player);
        if (row == DiscardRow)
            session.Discard();
        else
            session.Save(player, _title, row == ConvertRow);
    }
}
