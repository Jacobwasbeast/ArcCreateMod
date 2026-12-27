using System;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;

namespace ArcCreate.Screens;

internal abstract class PanelScene : UILegacyScene
{
    private const float Inset = 9.0f;
    private const float TitleRoom = 23.0f;
    private const float PanelRoom = 32.0f;

    protected PanelScene(int pad, UILayer layer) : base(pad, layer)
    {
    }

    protected abstract string Title { get; }

    protected virtual float ListHeight => List.ContentHeight();

    public override void Draw(MenuPainter painter)
    {
        float width = List.Width + Inset * 2.0f;
        float height = ListHeight;
        float x = MathF.Floor((Frame.Width - width) / 2.0f);
        float y = MathF.Floor(CompactTop(height + PanelRoom));
        MenuLegacyArt.Panel(painter, x, y, x + width, y + height + PanelRoom, 1.0f);
        painter.Text(Title, (int)(x + Inset), (int)(y + Inset), MenuLegacyArt.DefaultLabel, false);
        List.Place(x + Inset, y + TitleRoom, height);
        List.Draw(painter, 1.0f);
    }
}
