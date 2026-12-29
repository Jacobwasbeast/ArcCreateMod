using System;
using Arc.Api.Client.Screen;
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

    protected virtual float HeaderHeight => 0.0f;

    protected virtual float SideRoom => 0.0f;

    private float BodyHeight => ListHeight + HeaderHeight;

    public override bool InputBlocked() => TextPrompt.IsOpen(this);

    public override bool Measure()
    {
        float unusable = Frame.Height - Frame.Bottom + 2.0f * CompactMargin;
        int height = Math.Max(MenuFrame.CompactHeight, (int)MathF.Ceiling(BodyHeight + PanelRoom + unusable));
        if (Frame.MinHeight == height)
            return false;
        Frame.MinHeight = height;
        return true;
    }

    public override void Draw(MenuPainter painter)
    {
        float width = List.Width + SideRoom + Inset * 2.0f;
        float header = HeaderHeight;
        float height = BodyHeight;
        float x = MathF.Floor((Frame.Width - width) / 2.0f);
        float y = MathF.Floor(CompactTop(height + PanelRoom));
        MenuLegacyArt.Panel(painter, x, y, x + width, y + height + PanelRoom, 1.0f);
        painter.Text(Title, (int)(x + Inset), (int)(y + Inset), MenuLegacyArt.DefaultLabel, false);
        DrawHeader(painter, x + Inset, y + TitleRoom, width - Inset * 2.0f);
        List.Place(x + Inset, y + TitleRoom + header, height - header);
        List.Draw(painter, 1.0f);
    }

    protected virtual void DrawHeader(MenuPainter painter, float x, float y, float width)
    {
    }
}
